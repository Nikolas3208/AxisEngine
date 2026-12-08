using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Resources;
using OpenTK.Graphics.OpenGL4;
using System.Resources;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLRenderer : IRenderer
    {
        private readonly IResourceManager _resourceManager;

        private readonly Dictionary<Type, List<IDrawCommand>> _drawCommands;
        private readonly List<IRenderSystem> _renderSystems;

        public OpenGLRenderer(IResourceManager resourceManager)
        {
            _resourceManager = resourceManager;

            _drawCommands = new Dictionary<Type, List<IDrawCommand>>();
            _renderSystems = new List<IRenderSystem>();
        }

        private IReadOnlyList<IDrawCommand> GetDrawCommands(Type type)
        {
            return _drawCommands.TryGetValue(type, out var list)
                ? list
                : Array.Empty<IDrawCommand>();
        }

        public void RegisterRenderSystem(IRenderSystem renderSystem)
        {
            _renderSystems.Add(renderSystem);
        }

        public void Add(IDrawCommand drawbleCmd)
        {
            var type = drawbleCmd.GetType();

            if(_drawCommands.TryGetValue(type, out var drawCommands))
            {
                drawCommands.Add(drawbleCmd);
            }
            else
            {
                drawCommands = new List<IDrawCommand>();
                drawCommands.Add(drawbleCmd);


                _drawCommands.Add(type, drawCommands);
            }
        }

        public void Render()
        {
            try
            {
                foreach (var renderSystem in _renderSystems)
                {
                    renderSystem.Render(GetDrawCommands(renderSystem.SupportedDrawCommand), _resourceManager);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            _drawCommands.Clear();
        }

        public void Resize(int width, int height)
        {
            GL.Viewport(0, 0, width, height);
        }

        public void Dispose()
        {
            _drawCommands.Clear();
            _renderSystems.Clear();
        }
    }
}
