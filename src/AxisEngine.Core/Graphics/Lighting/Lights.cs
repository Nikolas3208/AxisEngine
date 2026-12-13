using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Lighting;

public abstract class Light : IComponent
{
    public bool Enabled { get; set; } = true;
    public Vector3 Color { get; set; } = Vector3.One;
    public float Intensity { get; set; } = 1;
}

public sealed class DirectionLight : Light
{
    public Vector3 Direction { get; set; } = -Vector3.UnitZ;
}

public class PointLight : Light
{
    public Vector3 Position { get; set; } = Vector3.UnitZ;
    public float Range { get; set; } = 5;
}

public sealed class SpotLight : PointLight
{
    public Vector3 Direction { get; set; } = -Vector3.UnitZ;
    public float InnerAngleDegrees { get; set; } = 15;
    public float OuterAngleDegrees { get; set; } = 25;
}
