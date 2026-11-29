using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Resources
{
    public interface IResourceCreator
    {
        public Type SupportedType { get; }

        public IResource Create(IAsset asset, IResourceManager resourceManager);
    }
}
