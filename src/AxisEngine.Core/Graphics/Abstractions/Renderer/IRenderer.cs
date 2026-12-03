namespace AxisEngine.Core.Graphics.Abstractions.Renderer
{
    public interface IRenderer : IDisposable
    {
        void RegisterRenderSystem(IRenderSystem renderSystem);
        void Add(IDrawCommand drawbleCmd);

        void Render();

        void Resize(int width, int height);
    }
}
