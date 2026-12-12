using AxisEngine.Assets;
using AxisEngine.Core.Application;
using AxisEngine.Core.Application.Abstractions;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.Core.Resources;

namespace AxisEngine
{
    public class Application : IApplication
    {
        private readonly Input _input;

        protected readonly ApplicationOptions applicationOptions;

        protected readonly IWindow window;
        protected readonly IRenderer renderer;
        protected readonly IInput input;
        protected IAssetManager assetManager;
        protected IAssetLoadingQueue assetLoadingQueue;
        protected IResourceManager resourceManager;
        protected IResourceLoadingQueue resourceLoadingQueue;

        public Application(ApplicationOptions options)
        {
            applicationOptions = options;

            assetManager = new AssetManager("Assets");
            assetLoadingQueue = new AssetLoadingQueue(assetManager);
            assetManager.SetLoadingQueue(assetLoadingQueue);

            resourceManager = new ResourceManager(assetManager);
            resourceLoadingQueue = new ResourceLoadingQueue(resourceManager, assetManager);

            resourceManager.SetResourceLoadingQueue(resourceLoadingQueue);

            var registry = new GraphicsBackendRegistry();
            var factory = registry.Resolve(options.Api);
            var graphicsContext = factory.Create(options, resourceManager);

            window = graphicsContext.Window;
            renderer = graphicsContext.Renderer;
            input = graphicsContext.Input;

            _input = new Input(input);

            window.OnLoad += OnLoad;
            window.OnUpdate += OnUpdate;
            window.OnRender += OnRender;
            window.OnResize += OnResize;
            window.OnClose += OnClose;

        }

        protected virtual void OnLoad()
        {

        }

        protected virtual void OnUpdate(float dt)
        {
            Time.DeltaTime = dt;
            Time.TotalTime += dt;
        }

        protected virtual void OnRender()
        {

        }

        protected virtual void OnResize(EventArgsResize e)
        {

        }

        protected virtual void OnClose()
        {
            Dispose();
        }

        public void Run() => window.Run();

        public virtual void Dispose()
        {
            renderer.Dispose();
            resourceManager.Dispose();
            assetManager.Dispose();
            window.Dispose();
        }
    }
}
