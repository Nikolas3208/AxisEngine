namespace AxisEngine.Core.Graphics
{
    public enum PixelInternalFormat
    {
        Rgb8,
        Rgb16f,
        Rgb32i,
        Depth,
        Depth24,
        Depth24Stencil8
    }

    public enum PixelFormat
    {
        Rgb,
        Rgba,
        RgbInt,
        RgbaInt,
        Depth,
        DepthStensil,
    }

    public enum PixelType
    {
        Float,
        UnsignedInt,
        UnsignedInt248,
        UnsignedByte
    }

    public enum FrameBufferAttachment
    {
        ColorAttachment0,
        DepthAttachment,
        StensilAttachment,
        DepthStencilAttachment
    }

    public enum TextureTarget
    {
        Texture2D
    }

    public enum FrameBufferTarget
    {
        FrameBuffer,
        DrawFrameBuffer,
        ReadFrameBuffer
    }

    public struct FrameBufferSpec
    {
        public int Width;
        public int Height;

        public FrameBufferAttachmentSpec[] FrameBufferAttachmentSpecs;

        public FrameBufferTarget FrameBufferTarget { get; }

        public FrameBufferSpec(FrameBufferTarget frameBufferTarget, int width, int height, params FrameBufferAttachmentSpec[] frameBufferAttachmentSpecs)
        {
            FrameBufferTarget = frameBufferTarget;

            Width = width;
            Height = height;

            FrameBufferAttachmentSpecs = frameBufferAttachmentSpecs;
        }

        public void Resize(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }

    public struct FrameBufferAttachmentSpec
    {
        public string Name { get; }

        public TextureTarget TextureTarget { get; }
        public PixelInternalFormat PixelInternalFormat { get; }
        public PixelFormat PixelFormat { get; }
        public PixelType PixelType { get; }

        public FrameBufferAttachment FrameBufferAttachment { get; }

        public FrameBufferAttachmentSpec(string name, TextureTarget textureTarget, PixelInternalFormat pixelInternalFormat, PixelFormat pixelFormat, PixelType pixelType, FrameBufferAttachment frameBufferAttachment)
        {
            Name = name;

            TextureTarget = textureTarget;

            PixelInternalFormat = pixelInternalFormat;
            PixelFormat = pixelFormat;
            PixelType = pixelType;

            FrameBufferAttachment = frameBufferAttachment;
        }

    }
}
