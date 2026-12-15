using AxisEngine.Core.Graphics;
using OpenTK.Graphics.OpenGL4;

using TextureTarget = OpenTK.Graphics.OpenGL4.TextureTarget;
using PixelInternalFormat = OpenTK.Graphics.OpenGL4.PixelInternalFormat;
using PixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;
using PixelType = OpenTK.Graphics.OpenGL4.PixelType;

namespace AxisEngine.OpenGLBackend
{
    public static class EnumsToOpenGL
    {
        public static TextureTarget Convert(Core.Graphics.TextureTarget textureTarget)
        {
            switch (textureTarget)
            {
                case Core.Graphics.TextureTarget.Texture2D:
                    return TextureTarget.Texture2D;
            }

            return TextureTarget.Texture2D;
        }

        public static FramebufferTarget Convert(FrameBufferTarget frameBufferTarget)
        {
            switch (frameBufferTarget)
            {
                case FrameBufferTarget.FrameBuffer:
                    return FramebufferTarget.Framebuffer;
                case FrameBufferTarget.DrawFrameBuffer:
                    return FramebufferTarget.DrawFramebuffer;
                case FrameBufferTarget.ReadFrameBuffer:
                    return FramebufferTarget.ReadFramebuffer;
            }

            return FramebufferTarget.Framebuffer;
        }

        public static PixelInternalFormat Convert(Core.Graphics.PixelInternalFormat pixelInternalFormat)
        {
            switch(pixelInternalFormat)
            {
                case Core.Graphics.PixelInternalFormat.Rgb8:
                    return PixelInternalFormat.Rgb8;
                case Core.Graphics.PixelInternalFormat.Rgb16f:
                    return PixelInternalFormat.Rgb16f;
                case Core.Graphics.PixelInternalFormat.Rgb32i:
                    return PixelInternalFormat.Rgb32i;
                case Core.Graphics.PixelInternalFormat.Depth:
                    return PixelInternalFormat.DepthComponent;
                case Core.Graphics.PixelInternalFormat.Depth24:
                    return PixelInternalFormat.DepthComponent24;
                case Core.Graphics.PixelInternalFormat.Depth24Stencil8:
                    return PixelInternalFormat.Depth24Stencil8;
            }

            return PixelInternalFormat.Rgb;
        }

        public static PixelFormat Convert(Core.Graphics.PixelFormat pixelFormat)
        {
            switch (pixelFormat)
            {
                case Core.Graphics.PixelFormat.Rgb:
                    return PixelFormat.Rgb;
                case Core.Graphics.PixelFormat.Rgba:
                    return PixelFormat.Rgba;
                case Core.Graphics.PixelFormat.RgbInt:
                    return PixelFormat.RgbInteger;
                case Core.Graphics.PixelFormat.RgbaInt:
                    return PixelFormat.RgbaInteger;
                case Core.Graphics.PixelFormat.Depth:
                    return PixelFormat.DepthComponent;
                case Core.Graphics.PixelFormat.DepthStensil:
                    return PixelFormat.DepthStencil;
            }

            return PixelFormat.Rgb;
        }

        public static PixelType Convert(Core.Graphics.PixelType pixelType)
        {
            switch (pixelType)
            {
                case Core.Graphics.PixelType.Float:
                    return PixelType.Float;
                case Core.Graphics.PixelType.UnsignedInt:
                    return PixelType.UnsignedInt;
                case Core.Graphics.PixelType.UnsignedInt248:
                    return PixelType.UnsignedInt248;
                case Core.Graphics.PixelType.UnsignedByte:
                    return PixelType.UnsignedByte;
            }

            return PixelType.Float;
        }

        public static FramebufferAttachment Convert(FrameBufferAttachment frameBufferAttachment)
        {
            switch (frameBufferAttachment)
            {
                case FrameBufferAttachment.ColorAttachment0:
                    return FramebufferAttachment.ColorAttachment0;
                case FrameBufferAttachment.DepthAttachment:
                    return FramebufferAttachment.DepthAttachment;
                case FrameBufferAttachment.StensilAttachment:
                    return FramebufferAttachment.StencilAttachment;
                case FrameBufferAttachment.DepthStencilAttachment:
                    return FramebufferAttachment.DepthStencilAttachment;
            }

            return FramebufferAttachment.ColorAttachment0;
        }
    }
}
