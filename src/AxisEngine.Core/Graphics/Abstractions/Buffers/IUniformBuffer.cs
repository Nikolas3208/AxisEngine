namespace AxisEngine.Core.Graphics.Abstractions.Buffers
{
    public interface IUniformBuffer<T> : IBuffer where T : struct
    {
        public void SetData(T data);

        public void SetSubData<T2>(T2 data, int offset, int size) where T2 : struct;
    }
}
