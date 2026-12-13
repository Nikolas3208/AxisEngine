using AxisEngine.Core.Graphics.Lighting;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace SundBox;

public sealed class OrbitLight : EntityScript
{
    private float _time;
    private PointLight _light = null!;

    protected override void OnStart()
    {
        _light = Entity.Get<PointLight>() ??
            throw new InvalidOperationException("OrbitLight needs a PointLight.");
    }

    protected override void OnUpdate(float deltaTime)
    {
        _time += deltaTime;
        _light.Position = new Vector3(1.8f * MathF.Sin(_time), 0.7f * MathF.Cos(_time), 1.45f);
    }
}
