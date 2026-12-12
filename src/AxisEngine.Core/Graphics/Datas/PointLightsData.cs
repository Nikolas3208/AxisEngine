using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AxisEngine.Core.Graphics.Datas
{
    [InlineArray(PointLightsData.MaxLights)]
    public struct PointLightArray
    {
        private PointLightData _element0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PointLightsData
    {
        public const int MaxLights = 10;

        public int Count;
        private int _pad0, _pad1, _pad2;

        public PointLightArray Lights;
    }
}
