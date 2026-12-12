namespace AxisEngine.Core.Graphics.Abstractions.Renderer
{
    public interface IRenderer : IDisposable
    {
        void RegisterRenderSystem(IRenderSystem renderSystem);
        void Add(IDrawCommand drawbleCmd);

        IReadOnlyList<T> GetDrawCommands<T>() where T : IDrawCommand;

        void Render();

        void Resize(int width, int height);
    }
}
