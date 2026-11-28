using AxisEngine.Core.Application;
using AxisEngine.Core.Resources;
namespace AxisEngine.Core.Graphics.Abstractions
{
    public interface IGraphicsBackendFactory
    {
        GraphicsContext Create(ApplicationOptions options, IResourceManager resourceManager);
    }
}
