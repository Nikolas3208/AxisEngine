using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.Resources;

internal sealed class LightingFramebuffer : IDisposable
{
    private int _handle, _color, _depth, _width, _height;
    private readonly int[] _viewport = new int[4];

    public void Render(Action draw)
    {
        GL.GetInteger(GetPName.Viewport, _viewport);
        int width = _viewport[2], height = _viewport[3];
        if (width <= 0 || height <= 0) return;

        int read = GL.GetInteger(GetPName.ReadFramebufferBinding);
        int target = GL.GetInteger(GetPName.DrawFramebufferBinding);
        int buffer = GL.GetInteger(GetPName.RenderbufferBinding);
        bool depthTest = GL.IsEnabled(EnableCap.DepthTest);
        try
        {
            Bind(width, height);
            GL.Viewport(0, 0, width, height);
            GL.Enable(EnableCap.DepthTest);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            draw();

            GL.BindFramebuffer(FramebufferTarget.DrawFramebuffer, target);
            GL.BlitFramebuffer(0, 0, width, height,
                _viewport[0], _viewport[1], _viewport[0] + width, _viewport[1] + height,
                ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
        }
        finally
        {
            GL.BindFramebuffer(FramebufferTarget.ReadFramebuffer, read);
            GL.BindFramebuffer(FramebufferTarget.DrawFramebuffer, target);
            GL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, buffer);
            GL.Viewport(_viewport[0], _viewport[1], width, height);
            if (!depthTest) GL.Disable(EnableCap.DepthTest);
        }
    }

    private void Bind(int width, int height)
    {
        if (_handle == 0)
        {
            _handle = GL.GenFramebuffer();
            _color = GL.GenRenderbuffer();
            _depth = GL.GenRenderbuffer();
        }
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, _handle);
        if (width == _width && height == _height) return;

        Attach(_color, RenderbufferStorage.Rgba8, FramebufferAttachment.ColorAttachment0);
        Attach(_depth, RenderbufferStorage.DepthComponent24, FramebufferAttachment.DepthAttachment);
        var status = GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
        if (status != FramebufferErrorCode.FramebufferComplete)
            throw new InvalidOperationException($"Lighting framebuffer: {status}");
        _width = width;
        _height = height;

        void Attach(int handle, RenderbufferStorage format, FramebufferAttachment attachment)
        {
            GL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, handle);
            GL.RenderbufferStorage(RenderbufferTarget.Renderbuffer, format, width, height);
            GL.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, attachment,
                RenderbufferTarget.Renderbuffer, handle);
        }
    }

    public void Dispose()
    {
        if (_handle == 0) return;
        GL.DeleteFramebuffer(_handle);
        GL.DeleteRenderbuffer(_color);
        GL.DeleteRenderbuffer(_depth);
        _handle = _color = _depth = _width = _height = 0;
    }
}
