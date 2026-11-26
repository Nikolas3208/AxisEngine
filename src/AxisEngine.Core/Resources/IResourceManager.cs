namespace AxisEngine.Core.Resources
{
    public interface IResourceManager
    {
        public bool TryGet<T>(Guid id, out T resource);
    }
}
