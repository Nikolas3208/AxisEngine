using AxisEngine.Core.Graphics.Events;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Abstractions
{
    public interface IWindow : IDisposable
    {
        event Action? OnLoad;
        event Action<float>? OnUpdate;
        event Action? OnRender;
        event Action<EventArgsResize>? OnResize;
        event Action? OnClose;

        void Run();

        void ClearBuffers(ClearBufferMask mask);
        void ClearColor(Color3 color);
        void ClearColor(Color4 color);

        void SwapBuffers();
    }
}
