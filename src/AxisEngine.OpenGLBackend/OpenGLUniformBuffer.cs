using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Enums;
using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLUniformBuffer<T> : IUniformBuffer<T> where T : struct
    {
        private int _size = 0;

        public int Handle { get; }

        public OpenGLUniformBuffer(UniformBufferPoint uniformBufferPoint)
        {
            _size = Marshal.SizeOf<T>();

            Handle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.UniformBuffer, Handle);
            GL.BufferData(BufferTarget.UniformBuffer, _size, IntPtr.Zero, BufferUsageHint.StaticDraw);
            GL.BindBuffer(BufferTarget.UniformBuffer, 0);

            GL.BindBufferBase(BufferRangeTarget.UniformBuffer, (int)uniformBufferPoint, Handle);
        }

        public void SetData(T data)
        {
            GL.BindBuffer(BufferTarget.UniformBuffer, Handle);
            GL.BufferData(BufferTarget.UniformBuffer, _size, ref data, BufferUsageHint.StaticDraw);
            GL.BindBuffer(BufferTarget.UniformBuffer, 0);
        }

        public void SetSubData<T2>(T2 data, int offset, int size) where T2 : struct
        {
            GL.BindBuffer(BufferTarget.UniformBuffer, Handle);
            GL.BufferSubData(BufferTarget.UniformBuffer, offset, size, ref data);
            GL.BindBuffer(BufferTarget.UniformBuffer, 0);
        }

        public void Bind()
        {
            GL.BindBuffer(BufferTarget.UniformBuffer, Handle);
        }

        public void Unbind()
        {
            GL.BindBuffer(BufferTarget.UniformBuffer, 0);
        }

        public void Dispose()
        {
            if (Handle != 0)
            {
                GL.BindBuffer(BufferTarget.UniformBuffer, 0);
                GL.DeleteBuffer(Handle);
            }
        }
    }
}
