using AxisEngine;
using AxisEngine.Core.Application;
using AxisEngine.Core.Application.Abstractions;
using AxisEngine.Core.Resources;
using System.ComponentModel;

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

