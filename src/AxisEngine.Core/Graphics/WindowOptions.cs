namespace AxisEngine.Core.Graphics
{
    public struct WindowOptions
    {
        public int Width { get; }
        public int Height { get; }

        public string Title { get; }

        public WindowOptions()
        {
            Width = 1920;
            Height = 1080;

            Title = "Window";
        }

        public WindowOptions(int width, int height, string title)
        {
            Width = width;
            Height = height;
            Title = title;
        }
    }
}
