using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.OpenGLBackend;

namespace AxisEngine
{
    public class GraphicsBackendRegistry
    {
        private readonly Dictionary<GraphicsApi, Func<IGraphicsBackendFactory>> _factories = new();

        public GraphicsBackendRegistry()
        {
            Register(GraphicsApi.OpenGL, () => new OpenGLBackendFactory());
        }

        public void Register(GraphicsApi api, Func<IGraphicsBackendFactory> factoryCreator)
        {
            _factories[api] = factoryCreator;
        }

        public IGraphicsBackendFactory Resolve(GraphicsApi api)
        {
            if (!_factories.TryGetValue(api, out var creator))
                throw new NotSupportedException($"Graphics API '{api}' is not registered.");

            return creator();
        }
    }
}
