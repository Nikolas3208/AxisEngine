using AxisEngine.Core.Graphics.Abstractions.Buffers;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend
{
    internal class OpenGLFramebuffer : IFramebuffer
    {
        public int Handle { get; }

        public int Width { get; }
        public int Height { get; }

        public void Bind()
        {
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, Handle);
        }

        public void Unbind()
        {
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        }

        public void Resize(int width, int height)
        {
            
        }

        public void Dispose()
        {
            if(Handle != 0)
            {
                GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
                GL.DeleteFramebuffer(Handle);
            }
        }
    }
}
