using AxisEngine.Core.Graphics;

namespace AxisEngine.Core.Application
{
    public struct ApplicationOptions
    {
        public GraphicsApi Api { get; }
        public ApplicationMode Mode { get; }
        public WindowOptions WindowOptions { get; }

        public ApplicationOptions()
        {
            Api = GraphicsApi.OpenGL;
            Mode = ApplicationMode.Debug;
            WindowOptions = new WindowOptions();
        }

        public ApplicationOptions(
            WindowOptions windowOptions,
            GraphicsApi api,
            ApplicationMode mode)
        {
            WindowOptions = windowOptions;
            Api = api;
            Mode = mode;
        }
    }
}
