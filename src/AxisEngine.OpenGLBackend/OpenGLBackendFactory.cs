using AxisEngine.Core.Application;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.OpenGLBackend.RendersSystem;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLBackendFactory : IGraphicsBackendFactory
    {
        private void SetAllRenderSystem(IRenderer renderer)
        {
            renderer.RegisterRenderSystem(new OpenGLMeshRenderSystem());
        }

        public GraphicsContext Create(ApplicationOptions options)
        {
            IWindow window = new OpenGLWindow(options.WindowOptions);
            IGpuResourceManager resourceManager = new GpuResourceManager(new Dictionary<Type, IGpuResource>(), new Dictionary<Type, IGpuResource>());
            IRenderer renderer = new OpenGLRenderer(resourceManager);

            SetAllRenderSystem(renderer);

            return new GraphicsContext(window, renderer);
        }
    }
}
