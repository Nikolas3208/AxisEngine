namespace AxisEngine.Core.Graphics.Events
{
    public class EventArgsResize
    {
        public int Width { get; }
        public int Height { get; }
        public EventArgsResize(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }
}
