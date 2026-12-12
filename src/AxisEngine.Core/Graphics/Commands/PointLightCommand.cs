using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct PointLightCommand : IDrawCommand
    {
        public Vector3 Position { get; }

        public Color3 Color { get; }

        public float Constant { get; }
        public float Linear { get; }
        public float Quadratic { get; }

        public PointLightCommand(Vector3 position, Color3 color,  float constant, float linear, float quadratic)
        {
            Position = position;

            Color = color;

            Constant = constant;
            Linear = linear;
            Quadratic = quadratic;
        }
    }
}
