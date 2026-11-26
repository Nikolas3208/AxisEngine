using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Renderer
{
    public interface IRenderSystem : IDisposable
    {
        Type SupportedDrawCommand { get; }

        int Priority { get; }

        void Render(IReadOnlyList<IDrawCommand> drawCommands, IResourceManager gpuResourceManager);
    }
}
