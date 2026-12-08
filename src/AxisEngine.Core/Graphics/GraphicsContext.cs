using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;

namespace AxisEngine.Core.Graphics
{
    public class GraphicsContext
    {
        public IWindow Window { get; }
        public IRenderer Renderer { get; }
        public IInput Input { get; }

        public GraphicsContext(IWindow window, IRenderer renderer, IInput input)
        {
            Window = window;
            Renderer = renderer;
            Input = input;
        }
    }
}
