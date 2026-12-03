namespace AxisEngine.Core.Graphics.Abstractions.Buffers
{
    public interface IFremebuffer : IBuffer
    {
        public int Width { get; }
        public int Height { get; }
    }
}
