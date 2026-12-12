using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct SpotLightCommand : IDrawCommand
    {
        public Vector3 Position { get; }
        public Vector3 Direction { get; }

        public Color3 Diffuse { get; }
        public Color3 Ambient { get; }
        public Color3 Specular { get; }

        public float Constant { get; }
        public float Linear { get; }
        public float Quadratic { get; }

        public float CutOff { get; }
        public float OuterCutOff { get; }

        public SpotLightCommand(Vector3 position, Vector3 direction, Color3 diffuse, Color3 ambient, Color3 specular, float constant, float linear, float quadratic, float cutOff, float outerCutOff)
        {
            Position = position;
            Direction = direction;

            Diffuse = diffuse;
            Ambient = ambient;
            Specular = specular;

            Constant = constant;
            Linear = linear;
            Quadratic = quadratic;

            CutOff = cutOff;
            OuterCutOff = outerCutOff;
        }
    }
}
