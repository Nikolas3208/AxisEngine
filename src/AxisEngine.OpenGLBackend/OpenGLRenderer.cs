using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLRenderer : IRenderer
    {
        private readonly IResourceManager _resourceManager;

        private IFrameBuffer _frameBuffer;

        private readonly Dictionary<Type, List<IDrawCommand>> _drawCommands;
        private readonly Dictionary<RenderPass, List<IRenderSystem>> _renderSystems;
        private readonly Dictionary<RenderPass, IFrameBuffer> _drawBuffers;

        private int _width;
        private int _height;

        public OpenGLRenderer(IResourceManager resourceManager)
        {
            _resourceManager = resourceManager;

            _drawCommands = new Dictionary<Type, List<IDrawCommand>>();
            _renderSystems = new Dictionary<RenderPass, List<IRenderSystem>>();
            _drawBuffers = new Dictionary<RenderPass, IFrameBuffer>();

            _frameBuffer = new OpenGLFrameBuffer();

            _frameBuffer.SetSpecification(new Core.Graphics.FrameBufferSpec(Core.Graphics.FrameBufferTarget.FrameBuffer,
                4096,
                4096,
                new Core.Graphics.FrameBufferAttachmentSpec(
                    "ShadowMap",
                    Core.Graphics.TextureTarget.Texture2D,
                    Core.Graphics.PixelInternalFormat.Depth,
                    Core.Graphics.PixelFormat.Depth,
                    Core.Graphics.PixelType.Float,
                    Core.Graphics.FrameBufferAttachment.DepthAttachment)));
        }

        private List<IRenderSystem> GetOrCreateRenderSystemStore(RenderPass pass)
        {
            if (_renderSystems.TryGetValue(pass, out var systems))
                return systems;

            systems = new List<IRenderSystem>();
            _renderSystems.TryAdd(pass, systems);

            return systems;
        }

        private bool bind = false;

        private void BeginFrame(RenderPass renderPass)
        {
            if (renderPass.Equals(RenderPass.Shadow) && !bind)
            {
                _frameBuffer.Bind();
                bind = true;
            }
        }

        private void EndFrame(RenderPass renderPass)
        {
            if (renderPass.Equals(RenderPass.Shadow))
            {
                _frameBuffer.Unbind(_width, _height);
                bind = false;
            }

        }

        private void ResizeFramebuffers(int width, int height)
        {
            foreach(var framebuffer in _drawBuffers)
            {
                framebuffer.Value.Resize(width, height);
            }
        }

        public IReadOnlyList<T> GetDrawCommands<T>() where T : IDrawCommand
        {
            var type = typeof(T);

            if (_drawCommands.TryGetValue(type, out var commands))
                return commands.OfType<T>().ToList();

            return new List<T>();
        }

        public void RegisterRenderSystem(IRenderSystem renderSystem)
        {
            var systems = GetOrCreateRenderSystemStore(renderSystem.SupportedPass);

            systems.Add(renderSystem);
        }

        public void Add(IDrawCommand drawbleCmd)
        {
            var type = drawbleCmd.GetType();

            if (_drawCommands.TryGetValue(type, out var drawCommands))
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
            var sortedPass = _renderSystems.OrderBy(r => (int)r.Key);

            foreach(var pass in sortedPass)
            {
                BeginFrame(pass.Key);

                if (!pass.Key.Equals(RenderPass.Shadow))
                    _frameBuffer.Use("ShadowMap", 10);

                var sortedSystems = pass.Value.OrderBy(s => s.Priority);

                foreach(var system in sortedSystems)
                {
                    system.Render(this, _resourceManager);
                }

                EndFrame(pass.Key);
            }

            _drawCommands.Clear();
        }

        public void Resize(int width, int height)
        {
            _width = width;
            _height = height;

            GL.Viewport(0, 0, width, height);
        }

        public void Dispose()
        {
            _drawCommands.Clear();
            _renderSystems.Clear();
        }
    }
}
