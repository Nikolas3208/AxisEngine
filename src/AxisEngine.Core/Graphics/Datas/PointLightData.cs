using AxisEngine.Mathematics;
using System.Runtime.InteropServices;

namespace AxisEngine.Core.Graphics.Datas
{
    [StructLayout(LayoutKind.Explicit, Size = 48)]
    public struct PointLightData
    {
        [FieldOffset(0)] public Vector3 Position;
        [FieldOffset(16)] public Color3 Color;
        [FieldOffset(32)] public float Constant;
        [FieldOffset(36)] public float Linear;
        [FieldOffset(40)] public float Quadratic;


        public PointLightData(Vector3 position, Color3 color, float constant, float linear, float quadratic)
        {
            Position = position;

            Color = color;

            Constant = constant;
            Linear = linear;
            Quadratic = quadratic;
        }
    }
}
