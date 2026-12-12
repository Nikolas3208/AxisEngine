using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct DirectionLightCommand : IDrawCommand
    {
        public Vector3 Direction { get; }

        public Color3 Color { get; }

        public DirectionLightCommand(Vector3 direction, Color3 color)
        {
            Direction = direction;

            Color = color;
        }
    }
}
