using AxisEngine.Core.Application;
using AxisEngine.Core.Application.Abstractions;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;

namespace AxisEngine
{
    public class Application : IApplication
    {
        protected readonly ApplicationOptions applicationOptions;

        protected readonly IWindow window;
        protected readonly IRenderer renderer;
        protected IAssetManager assetManager;
        protected IAssetLoadingQueue assetLoadingQueue;

        public Application(ApplicationOptions options)
        {
            applicationOptions = options;

            var registry = new GraphicsBackendRegistry();
            var factory = registry.Resolve(options.Api);
            var graphicsContext = factory.Create(options);

            window = graphicsContext.Window;
            renderer = graphicsContext.Renderer;
        }

        public void Run() => window.Run();

        public virtual void Dispose()
        {
            window.Dispose();
        }
    }
}
