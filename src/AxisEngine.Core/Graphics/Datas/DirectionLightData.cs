using AxisEngine.Mathematics;
using System.Runtime.InteropServices;

namespace AxisEngine.Core.Graphics.Datas
{
    [StructLayout(LayoutKind.Explicit, Size = 40)]
    public struct DirectionLightData
    {
        [FieldOffset(0)] public Vector3 Direction;
        [FieldOffset(16)] public Color3 Color;

        public DirectionLightData(Vector3 direction, Color3 color)
        {
            Direction = direction;

            Color = color;
        }
    }
}
