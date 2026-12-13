using AxisEngine.ECS;
using AxisEngine.Core.Graphics.Lighting;
using System.Diagnostics;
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
        protected World World { get; } = new();
        private readonly Stopwatch _clock = new();
        private bool _disposed;

        protected readonly IWindow window;
        protected readonly IRenderer renderer;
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
            window.OnLoad += _clock.Start;
            window.OnUpdate += UpdateScripts;
            window.OnRender += () => LightSystem.Submit(World, renderer);
        }

        private void UpdateScripts()
        {
            float deltaTime = (float)_clock.Elapsed.TotalSeconds;
            _clock.Restart();
            World.Update(deltaTime);
        }

        public void Run() => window.Run();

        public virtual void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            World.Dispose();
            renderer.Dispose();
            assetManager.Dispose();
            resourceManager.Dispose();
            window.Dispose();
        }
    }
}
