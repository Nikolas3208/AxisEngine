namespace AxisEngine.Core.Resources
{
    public interface IResourceManager
    {
        public bool TryGet<T>(Guid id, out T? resource) where T : IResource;

        public void RegisterResource<T>(Guid id, T resource) where T : IResource;
    }
}
