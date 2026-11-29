using AxisEngine.Core.Graphics.Abstractions.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLTexture2D : ITexture2D
    {
        public Guid Id { get; set; }

        public int Handle { get; }

        public OpenGLTexture2D()
        {
            
        }

        public void Use(int unit)
        {
            GL.ActiveTexture(TextureUnit.Texture0 + unit);
            GL.BindTexture(TextureTarget.Texture2D, Handle);
        }

        public void Dispose()
        {
            if(Handle != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, 0);
                GL.DeleteTexture(Handle);
            }
        }
    }
}
