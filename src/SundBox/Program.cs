using AxisEngine.Core.Application;
using AxisEngine.Core.Application.Abstractions;
using OpenTK.Mathematics;

namespace SundBox
{
    public class Program
    {
        public static void Main()
        {
            IApplication app = new SundBoxAppliction(new ApplicationOptions());
            app.Run();
        }
    }
}

