namespace AxisEngine.Core.Resources
{
    public interface IResourceManager : IDisposable
    {
        void SetResourceLoadingQueue(IResourceLoadingQueue resourceLoadingQueue);
        IResourceLoadingQueue GetResourceLoadingQueue();

        IResource? Get(Guid id);
        bool TryGet<T>(Guid id, out T? resource) where T : class, IResource;

        void RegisterResource(Guid id, IResource resource);
        void RegisterResource<T>(Guid id, T resource) where T : IResource;

        // Фабрика вызывается лениво, при первом использовании
        void SetPlaceholder<T>(PlaceholderKind kind, Func<T> factory) where T : class, IResource;
        // Один и тот же плейсхолдер для Loading и Error
        void SetPlaceholder<T>(Func<T> factory) where T : class, IResource;
    }
}
