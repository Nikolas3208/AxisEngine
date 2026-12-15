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
        private int _texture;

        public int Handle { get; }

        public int Width => FrameBufferSpec.Width;
        public int Height => FrameBufferSpec.Height;

        public FrameBufferSpec FrameBufferSpec { get; private set; }

        public OpenGLFrameBuffer()
        {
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
            _frameBufferTarget = EnumsToOpenGL.Convert(frameBufferSpec.FrameBufferTarget);

            GL.BindFramebuffer(_frameBufferTarget, Handle);

            GL.DrawBuffer(DrawBufferMode.None);
            GL.ReadBuffer(ReadBufferMode.None);

            foreach(var attachment in frameBufferSpec.FrameBufferAttachmentSpecs)
            {
                GenTexture(out _texture);

                CreateTexture(attachment, frameBufferSpec.Width, frameBufferSpec.Height, _texture);
            }

            var code = GL.CheckFramebufferStatus(_frameBufferTarget);

            if (code != FramebufferErrorCode.FramebufferComplete)
                throw new Exception($"Failed create FrameBuffer error code {code}");

            GL.BindFramebuffer(_frameBufferTarget, 0);
        }

        public void Bind()
        {
            GL.BindFramebuffer(_frameBufferTarget, Handle);
        }

        public void Unbind()
        {
            GL.BindFramebuffer(_frameBufferTarget, 0);
        }

        public void Unbind(int width, int height)
        {
            GL.BindFramebuffer(_frameBufferTarget, 0);
        }

        public void Use(int unit)
        {
            GL.ActiveTexture(TextureUnit.Texture0 + unit);
            GL.BindTexture(TextureTarget.Texture2D, _texture);
        }

        public void Clear()
        {
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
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
