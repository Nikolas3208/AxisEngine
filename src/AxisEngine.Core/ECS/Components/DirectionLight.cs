using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Components
{
    public class DirectionLight : IComponent
    {
        public Color3 Color { get; set; }

        public float Intensity { get; set; }
    }
}
