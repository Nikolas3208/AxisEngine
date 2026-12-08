using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Resources
{
    public class ResourceManager : IResourceManager
    {
        private readonly Dictionary<Guid, IResource> _resources = new();

        // Кешированные статусы: только Creating и Failed.
        // Ready выводится из _resources, NotLoaded означает "записи нет".
        private readonly Dictionary<Guid, ResourceStatus> _statuses = new();

        private readonly PlaceholderRegistry _placeholders = new();

        private readonly IAssetManager _assetManager;
        private IResourceLoadingQueue _resourceLoadingQueue = null!;

        public ResourceManager(IAssetManager assetManager)
        {
            _assetManager = assetManager;
        }

        public void SetResourceLoadingQueue(IResourceLoadingQueue queue) => _resourceLoadingQueue = queue;
        public IResourceLoadingQueue GetResourceLoadingQueue() => _resourceLoadingQueue;
        public void SetPlaceholder<T>(PlaceholderKind kind, Func<T> factory) where T : class, IResource
            => _placeholders.Set(kind, factory);

        public void SetPlaceholder<T>(Func<T> factory) where T : class, IResource
        {
            _placeholders.Set(PlaceholderKind.Loading, factory);
            _placeholders.Set(PlaceholderKind.Error, factory);
        }

        public void RegisterResource(Guid id, IResource resource)
        {
            if (!_resources.TryAdd(id, resource))
                throw new InvalidOperationException($"Resource with id {id} already exists.");

            // Ресурс создан: статус теперь выводится из _resources.
            _statuses.Remove(id);
        }

        public void RegisterResource<T>(Guid id, T resource) where T : IResource
            => RegisterResource(id, (IResource)resource);

        public IResource? Get(Guid id) => _resources.GetValueOrDefault(id);

        public ResourceStatus GetStatus(Guid id)
        {
            if (_resources.ContainsKey(id))
                return ResourceStatus.Ready;

            return _statuses.GetValueOrDefault(id, ResourceStatus.NotLoaded);
        }

        /// <summary>
        /// Помечает ресурс как неудавшийся. Вызывай из очереди создания, если создание ресурса
        /// завершилось ошибкой, иначе он навсегда останется в статусе Creating.
        /// </summary>
        public void MarkFailed(Guid id)
        {
            _statuses[id] = ResourceStatus.Failed;
        }

        /// <summary>
        /// Сбрасывает кешированный статус (Creating или Failed), чтобы следующий TryGet
        /// заново спросил менеджер ассетов. Нужно для повторной попытки и горячей перезагрузки.
        /// </summary>
        public void ResetStatus(Guid id)
        {
            _statuses.Remove(id);
        }

        public bool TryGet<T>(Guid id, out T? resource) where T : class, IResource
        {
            resource = null;

            if (_resources.TryGetValue(id, out var res))
            {
                if (res is T typed)
                {
                    resource = typed;
                    return true;
                }

                throw new InvalidCastException($"Resource {id} is {res.GetType()}, but {typeof(T)} was requested.");
            }

            // Статус уже известен: менеджер ассетов не спрашиваем, сразу отдаём заглушку.
            if (_statuses.TryGetValue(id, out var status))
            {
                var kind = status == ResourceStatus.Failed ? PlaceholderKind.Error : PlaceholderKind.Loading;
                return _placeholders.TryGet(kind, out resource);
            }

            switch (_assetManager.TryGet(id, out IAsset? asset))
            {
                case AssetStatus.Loading:
                    // Ассет ещё грузится. Менеджер ассетов приходится спрашивать дальше,
                    // иначе мы не узнаем, когда он станет готов.
                    return _placeholders.TryGet(PlaceholderKind.Loading, out resource);

                case AssetStatus.Ready:
                    if (asset is null)
                    {
                        // Ассет "готов", но его нет: это ошибка менеджера ассетов, не ждём вечно.
                        _statuses[id] = ResourceStatus.Failed;
                        return _placeholders.TryGet(PlaceholderKind.Error, out resource);
                    }

                    // Статус ставим до постановки в очередь: если очередь создаст ресурс сразу,
                    // RegisterResource сам уберёт запись.
                    _statuses[id] = ResourceStatus.Creating;
                    _resourceLoadingQueue.AddToQueue(asset);

                    return _placeholders.TryGet(PlaceholderKind.Loading, out resource);

                case AssetStatus.Failed:
                    _statuses[id] = ResourceStatus.Failed;
                    return _placeholders.TryGet(PlaceholderKind.Error, out resource);
            }

            return false;
        }

        public void Dispose()
        {
            foreach (var resource in _resources)
            {
                resource.Value.Dispose();
            }

            _resources.Clear();
            _statuses.Clear();
            _placeholders.Dispose();
        }
    }
}