namespace AxisEngine.Core.Graphics.Abstractions.Buffers
{
    public interface IFramebuffer : IBuffer
    {
        public int Width { get; }
        public int Height { get; }

        public void Resize(int width, int height);
    }
}
