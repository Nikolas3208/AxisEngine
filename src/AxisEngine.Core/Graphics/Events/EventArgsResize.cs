using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Events
{
    public class EventArgsResize
    {
        public Vector2i Size;

        public EventArgsResize(Vector2i size)
        {
            Size = size;
        }
    }
}
