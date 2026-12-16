using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Buffers;
using OpenTK.Graphics.OpenGL4;

using TextureTarget = OpenTK.Graphics.OpenGL4.TextureTarget;
using PixelInternalFormat = OpenTK.Graphics.OpenGL4.PixelInternalFormat;
using PixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;
using PixelType = OpenTK.Graphics.OpenGL4.PixelType;
using ClearBufferMask = OpenTK.Graphics.OpenGL4.ClearBufferMask;

namespace AxisEngine.OpenGLBackend
{
    internal class OpenGLFrameBuffer : IFrameBuffer
    {
        private FramebufferTarget _frameBufferTarget;
        private Dictionary<string, int> _textures; 

        public int Handle { get; }

        public int Width => FrameBufferSpec.Width;
        public int Height => FrameBufferSpec.Height;

        public FrameBufferSpec FrameBufferSpec { get; private set; }

        public OpenGLFrameBuffer()
        {
            _frameBufferTarget = FramebufferTarget.Framebuffer;
            _textures = new Dictionary<string, int>();

            Handle = GL.GenFramebuffer();
        }

        private void GenTexture(out int texture)
        {
            GL.GenTextures(1, out texture);
        }

        private void CreateTexture(FrameBufferAttachmentSpec frameBufferAttachmentSpec, int width, int height, int texture)
        {
            TextureTarget textureTarget = EnumsToOpenGL.Convert(frameBufferAttachmentSpec.TextureTarget);
            PixelInternalFormat pixelInternalFormat = EnumsToOpenGL.Convert(frameBufferAttachmentSpec.PixelInternalFormat);
            PixelFormat pixelFormat = EnumsToOpenGL.Convert(frameBufferAttachmentSpec.PixelFormat);
            PixelType pixelType = EnumsToOpenGL.Convert(frameBufferAttachmentSpec.PixelType);
            FramebufferAttachment frameBufferAttachment = EnumsToOpenGL.Convert(frameBufferAttachmentSpec.FrameBufferAttachment);

            GL.BindTexture(textureTarget, texture);

            GL.TexImage2D(textureTarget, 0, pixelInternalFormat, width, height, 0, pixelFormat, pixelType, nint.Zero);
            GL.TexParameter(textureTarget, TextureParameterName.TextureMinFilter, (int)All.Nearest);
            GL.TexParameter(textureTarget, TextureParameterName.TextureMagFilter, (int)All.Nearest);
            GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, frameBufferAttachment, textureTarget, texture, 0);

            GL.BindTexture(textureTarget, 0);
        }

        public void SetSpecification(FrameBufferSpec frameBufferSpec)
        {
            FrameBufferSpec = frameBufferSpec;

            _frameBufferTarget = EnumsToOpenGL.Convert(frameBufferSpec.FrameBufferTarget);

            GL.BindFramebuffer(_frameBufferTarget, Handle);

            GL.DrawBuffer(DrawBufferMode.None);
            GL.ReadBuffer(ReadBufferMode.None);

            foreach(var attachment in frameBufferSpec.FrameBufferAttachmentSpecs)
            {
                GenTexture(out int texture);

                CreateTexture(attachment, frameBufferSpec.Width, frameBufferSpec.Height, texture);

                _textures.TryAdd(attachment.Name, texture);
            }

            var code = GL.CheckFramebufferStatus(_frameBufferTarget);

            if (code != FramebufferErrorCode.FramebufferComplete)
                throw new Exception($"Failed create FrameBuffer error code {code}");

            GL.BindFramebuffer(_frameBufferTarget, 0);
        }

        public void Bind()
        {
            GL.Viewport(0, 0, Width, Height);
            GL.BindFramebuffer(_frameBufferTarget, Handle);
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
        }

        public void Unbind()
        {
            GL.BindFramebuffer(_frameBufferTarget, 0);
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
        }

        public void Unbind(int width, int height)
        {
            GL.BindFramebuffer(_frameBufferTarget, 0);
            GL.Viewport(0, 0, width, height);
        }

        public void Use(string name, int unit)
        {
            if(_textures.TryGetValue(name, out int texture))
            {
                GL.ActiveTexture(TextureUnit.Texture0 + unit);
                GL.BindTexture(TextureTarget.Texture2D, texture);
            }
        }

        public void Clear()
        {
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
        }

        public void Resize(int width, int height)
        {
            FrameBufferSpec.Resize(width, height);
            Dispose();

            SetSpecification(FrameBufferSpec);
        }

        public void Dispose()
        {
            foreach (var texture in _textures)
            {
                GL.BindTexture(TextureTarget.Texture2D, 0);
                GL.DeleteTexture(texture.Value);
            }

            if (Handle != 0)
            {
                GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
                GL.DeleteFramebuffer(Handle);
            }
        }
    }
}
