using AxisEngine.Core.Application;
namespace AxisEngine.Core.Graphics.Abstractions
{
    public interface IGraphicsBackendFactory
    {
        GraphicsContext Create(ApplicationOptions options);
    }
}
