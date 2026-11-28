using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Resources
{
    public class ResourceManager : IResourceManager
    {
        private Dictionary<Guid, IResource> _resources;

        private IAssetManager _assetManager;

        public ResourceManager(IAssetManager assetManager)
        {
            _assetManager = assetManager;

            _resources = new Dictionary<Guid, IResource>();
        }

        public void RegisterResource<T>(Guid id, T resource) where T : IResource
        {
            if (!_resources.TryAdd(id, resource))
                throw new Exception($"Resource with id {id} all ready exist.");
        }

        public bool TryGet<T>(Guid id, out T? resource) where T : IResource
        {
            resource = default(T);

            if (_resources.TryGetValue(id, out var res))
            {
                resource = (T)res;
                return true;
            }

            return false;
        }
    }
}
