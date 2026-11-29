using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Resources
{
    public interface IResourceLoadingQueue
    {
        void AddToQueue(IAsset asset);

        void RegisterResourceCreator(IResourceCreator resourceCreator);

        IResourceCreator GetResourceCreator(Type type);

        void LoadAll();
    }
}
