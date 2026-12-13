using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Components
{
    public class SpotLight : IComponent
    {
        public Vector3 Position { get; set; }
        public Vector3 Direction { get; set; }

        public Color3 Color { get; set; }

        public float Intesity { get; set; }

        public float Constant { get; set; }
        public float Linear { get; set; }
        public float Quadratic { get; set; }

        public float CutOff { get; set; }
        public float OuterCutOff { get; set; }

        public SpotLight()
        {

        }

        public SpotLight(Vector3 position, Vector3 direction, Color3 color, float intensity, float constant, float linear, float quadratic, float cutOff, float outerCutOff)
        {
            Position = position;
            Direction = direction;

            Color = color;
            Intesity = intensity;

            Constant = constant;
            Linear = linear;
            Quadratic = quadratic;

            CutOff = cutOff;
            OuterCutOff = outerCutOff;
        }
    }
}
