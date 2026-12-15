namespace AxisEngine.Core.Graphics.Abstractions.Buffers
{
    public interface IFrameBuffer : IBuffer
    {
        public int Width { get; }
        public int Height { get; }

        public void Resize(int width, int height);
    }
}
