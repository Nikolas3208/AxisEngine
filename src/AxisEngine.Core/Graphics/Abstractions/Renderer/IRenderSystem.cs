using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Renderer
{
    public interface IRenderSystem : IDisposable
    {
        public Type SupportedDrawCommand { get; }

        public int Priority { get; }

        public RenderPass SupportedPass { get; }

        //public void Render(IReadOnlyList<IDrawCommand> drawCommands, IResourceManager gpuResourceManager);
        public void Render(IRenderer renderer, IResourceManager gpuResourceManager);
    }
}
