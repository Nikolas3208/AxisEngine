using AxisEngine.Assets;
using AxisEngine.Core.Application;
using AxisEngine.Core.Application.Abstractions;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Resources;

namespace AxisEngine
{
    public class Application : IApplication
    {
        protected readonly ApplicationOptions applicationOptions;

        protected readonly IWindow window;
        protected readonly IRenderer renderer;
        protected IAssetManager assetManager;
        protected IResourceManager resourceManager;
        protected IAssetLoadingQueue assetLoadingQueue;

        public Application(ApplicationOptions options)
        {
            applicationOptions = options;

            assetManager = new AssetManager("Assets");
            resourceManager = new ResourceManager(assetManager);

            var registry = new GraphicsBackendRegistry();
            var factory = registry.Resolve(options.Api);
            var graphicsContext = factory.Create(options, resourceManager);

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
