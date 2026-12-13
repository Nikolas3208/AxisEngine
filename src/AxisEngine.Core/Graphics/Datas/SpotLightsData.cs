using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AxisEngine.Core.Graphics.Datas
{
    [InlineArray(SpotLightsData.MaxLights)]
    public struct SpotLightArray
    {
        private SpotLightData _element0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SpotLightsData
    {
        public const int MaxLights = 10;

        public int Count;
        private int _pad0, _pad1, _pad2;

        public SpotLightArray Lights;
    }
}
