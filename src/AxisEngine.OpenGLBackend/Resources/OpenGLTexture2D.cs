using AxisEngine.Core.Graphics.Abstractions.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLTexture2D : ITexture2D
    {
        private bool _repeat;
        private bool _smooth;
        
        public Guid Id { get; set; }

        public int Handle { get; }
        
        public int Width { get; }
        public int Height { get; }
        
        public bool Repeat { get => _repeat;
            set { _repeat = value; SetRepeat(value); }
        }
        public bool Smooth { get => _smooth;
            set { _smooth = value; SetSmooth(value); }
        }
        
        public OpenGLTexture2D(int handle, int width, int height, bool repeat, bool smooth)
        {
            Id = Guid.NewGuid();
            
            Handle = handle;
            Width = width;
            Height = height;
            Repeat = repeat;
            Smooth = smooth;
        }

        public OpenGLTexture2D(Guid id, int handle, int width, int height, bool repeat, bool smooth)
        {
            Id = id;
            
            Handle = handle;
            Width = width;
            Height = height;
            Repeat = repeat;
            Smooth = smooth;
        }

        private void SetRepeat(bool repeat)
        {
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, 
                repeat ? (int)TextureWrapMode.Repeat : (int)TextureWrapMode.ClampToBorder);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, 
                repeat ? (int)TextureWrapMode.Repeat : (int)TextureWrapMode.ClampToBorder);
        }

        private void SetSmooth(bool smooth)
        {
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, 
                smooth ? (int)TextureMinFilter.Linear : (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, 
                smooth ? (int)TextureMinFilter.Linear : (int)TextureMinFilter.Nearest);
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

        public static OpenGLTexture2D Create(Guid id, byte[] data, int width, int height, bool repeat, bool smooth)
        {
            int handle = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, handle);

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, width, height,
                    0, PixelFormat.Rgba, PixelType.UnsignedByte, data);

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter,
                smooth ? (int)TextureMinFilter.LinearMipmapLinear : (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter,
                smooth ? (int)TextureMinFilter.LinearMipmapLinear : (int)TextureMinFilter.Nearest);
            
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, 
                repeat ? (int)TextureWrapMode.Repeat : (int)TextureWrapMode.ClampToBorder);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, 
                repeat ? (int)TextureWrapMode.Repeat : (int)TextureWrapMode.ClampToBorder);

            GL.GenerateTextureMipmap(handle);
            //GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

            GL.BindTexture(TextureTarget.Texture2D, 0);

            return new OpenGLTexture2D(id, handle, width, height, repeat, smooth);
        }
    }
}
