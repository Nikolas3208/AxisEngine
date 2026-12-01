using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Resources
{
    public class ResourceManager : IResourceManager
    {
        private readonly Dictionary<Guid, IResource> _resources = new();
        private readonly HashSet<Guid> _pending = new(); // уже поставлены в очередь создания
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

            _pending.Remove(id);
        }

        public void RegisterResource<T>(Guid id, T resource) where T : IResource
            => RegisterResource(id, (IResource)resource);

        public IResource? Get(Guid id) => _resources.GetValueOrDefault(id);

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

            switch (_assetManager.TryGet(id, out IAsset? asset))
            {
                case AssetStatus.Loading:
                    return _placeholders.TryGet(PlaceholderKind.Loading, out resource);

                case AssetStatus.Ready:
                    // Ставим в очередь один раз, пока ресурс не будет создан
                    if (asset is not null && _pending.Add(id))
                        _resourceLoadingQueue.AddToQueue(asset);

                    return _placeholders.TryGet(PlaceholderKind.Loading, out resource);

                case AssetStatus.Failed:
                    return _placeholders.TryGet(PlaceholderKind.Error, out resource);
            }

            return false;
        }

        public void Dispose()
        {
            foreach(var resource in _resources)
            {
                resource.Value.Dispose();
            }

            _resources.Clear();
            _pending.Clear();
            _placeholders.Dispose();
        }
    }
}
