using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.ECS;

namespace AxisEngine.Core.Graphics.Lighting;

public sealed record LightCommand(Light Light) : IDrawCommand;

public static class LightSystem
{
    public static void Submit(World world, IRenderer renderer)
    {
        foreach (var entity in world.Entities)
        {
            SubmitLight(entity.Get<DirectionLight>());
            SubmitLight(entity.Get<PointLight>());
            SubmitLight(entity.Get<SpotLight>());
        }

        void SubmitLight(Light? light)
        {
            if (light is { Enabled: true, Intensity: > 0 })
                renderer.Add(new LightCommand(light));
        }
    }
}
