namespace AxisEngine.Core.Graphics.Abstractions.Buffers
{
    public interface IFrameBuffer : IBuffer
    {
        public int Width { get; }
        public int Height { get; }

        public void SetSpecification(FrameBufferSpec frameBufferSpec);

        public void Use(string name, int unit);

        public void Resize(int width, int height);
        
        public void Unbind(int width, int height);

        public void Clear();
    }
}
