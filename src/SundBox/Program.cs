using AxisEngine.Core.Application;
using AxisEngine.Core.Application.Abstractions;

namespace SundBox
{
    public class Program
    {
        public static void Main(string[] args)
        {
            using IApplication app = args.Contains("--lighting") || !Directory.Exists("Assets")
                ? new LightingDemo()
                : new SundBoxAppliction(new ApplicationOptions());
            app.Run();
        }
    }
}
