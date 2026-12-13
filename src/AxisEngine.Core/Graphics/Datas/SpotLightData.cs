using AxisEngine.Mathematics;
using System.Runtime.InteropServices;

namespace AxisEngine.Core.Graphics.Datas
{
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct SpotLightData
    {
        [FieldOffset(0)] public Vector3 Position;
        [FieldOffset(16)] public Vector3 Direction;

        [FieldOffset(32)] public Color3 Color;

        [FieldOffset(44)] public float Constant;
        [FieldOffset(48)] public float Linear;
        [FieldOffset(52)] public float Quadratic;

        [FieldOffset(56)] public float CutOff;
        [FieldOffset(60)] public float OuterCutOff;

        public SpotLightData(Vector3 position, Vector3 direction, Color3 color, float constant, float linear, float quadratic, float cutOff, float outerCutOff)
        {
            Position = position;
            Direction = direction;

            Color = color;

            Constant = constant;
            Linear = linear;
            Quadratic = quadratic;

            CutOff = cutOff;
            OuterCutOff = outerCutOff;
        }
    }
}
