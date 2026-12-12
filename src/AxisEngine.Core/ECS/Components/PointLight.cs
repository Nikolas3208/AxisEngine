using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Components
{
    public class PointLight : IComponent
    {
        public Vector3 Position { get; set; }

        public Color3 Color { get; set; }

        public float Intesity { get; set; }

        public float Constant { get; set; }
        public float Linear { get; set; }
        public float Quadratic { get; set; }

        public PointLight()
        {
            
        }

        public PointLight(Vector3 position, Color3 color, float intensity, float constant, float linear, float quadratic)
        {
            Position = position;

            Color = color;
            Intesity = intensity;

            Constant = constant;
            Linear = linear;
            Quadratic = quadratic;
        }
    }
}
