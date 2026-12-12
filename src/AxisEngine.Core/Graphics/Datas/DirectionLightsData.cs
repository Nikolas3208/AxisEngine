using AxisEngine.Mathematics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AxisEngine.Core.Graphics.Datas
{
    [InlineArray(DirectionLightsData.MaxLights)]
    public struct DirectionLightArray
    {
        private DirectionLightData _element0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct DirectionLightsData
    {
        public const int MaxLights = 10;

        public int Count;
        private int _pad0, _pad1, _pad2;

        public DirectionLightArray Lights; 
    }
}
