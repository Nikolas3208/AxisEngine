using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Resources
{
    public class ResourceLoadingQueue : IResourceLoadingQueue
    {
        public const int MaxLoadingTheFrame = 4;

        private readonly Dictionary<Type, IResourceCreator> _creators = new();
        private readonly IResourceManager _resourceManager;
        private readonly IAssetManager _assets;

        private readonly Queue<IAsset> _input = new();
        private readonly Stack<IAsset> _stack = new();   // текущая цепочка зависимостей
        private readonly HashSet<Guid> _inStack = new();

        public ResourceLoadingQueue(IResourceManager resourceManager, IAssetManager assets)
        {
            _resourceManager = resourceManager;
            _assets = assets;
        }

        public void AddToQueue(IAsset asset) => _input.Enqueue(asset);

        public void RegisterResourceCreator(IResourceCreator creator)
            => _creators[creator.SupportedType] = creator;

        public IResourceCreator GetResourceCreator(Type assetType)
        {
            for (Type? t = assetType; t is not null; t = t.BaseType)
                if (_creators.TryGetValue(t, out var c))
                    return c;

            throw new KeyNotFoundException($"No resource creator for asset type: {assetType}.");
        }

        public void LoadAll()
        {
            int created = 0;

            while (created < MaxLoadingTheFrame)
            {
                if (_stack.Count == 0)
                {
                    if (_input.Count == 0) break;

                    var root = _input.Dequeue();
                    if (_resourceManager.Get(root.Id) is null)
                        Push(root);
                    continue;
                }

                var asset = _stack.Peek();

                if (_resourceManager.Get(asset.Id) is not null) // уже создан другим путём
                {
                    Pop();
                    continue;
                }

                if (TryGetMissingDependence(asset, out Guid missing))
                {
                    PushDependence(asset, missing);
                    continue;
                }

                var resource = GetResourceCreator(asset.GetType()).Create(asset, _resourceManager);
                _resourceManager.RegisterResource(resource.Id, resource);
                Console.WriteLine($"Load Resource {resource.Id}.");
                Pop();
                created++;
            }
        }

        private bool TryGetMissingDependence(IAsset asset, out Guid missing)
        {
            if (asset.Data.Dependences is not null)
            {
                foreach (var id in asset.Data.Dependences)
                {
                    if (_resourceManager.Get(id) is null)
                    {
                        missing = id;
                        return true;
                    }
                }
            }
            missing = Guid.Empty;
            return false;
        }

        private void PushDependence(IAsset owner, Guid id)
        {
            if (_inStack.Contains(id))
                Fail($"Circular dependency: {Chain()} -> {id}");

            if (_assets.TryGet(id, out IAsset? dep) != AssetStatus.Ready)
                Fail($"Dependency {id} of {owner.Id} not found in asset manager. Chain: {Chain()}");

            Push(dep);
        }

        private void Push(IAsset a) { _stack.Push(a); _inStack.Add(a.Id); }
        private void Pop() { _inStack.Remove(_stack.Pop().Id); }

        private string Chain() => string.Join(" -> ", _stack.Reverse().Select(x => x.Id));

        private void Fail(string message)
        {
            _stack.Clear();
            _inStack.Clear();
            throw new InvalidOperationException(message);
        }
    }
}
