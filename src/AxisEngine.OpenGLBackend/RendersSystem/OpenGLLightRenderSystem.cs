using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Lighting;
using AxisEngine.Core.Resources;
using AxisEngine.Mathematics;

namespace AxisEngine.OpenGLBackend.RendersSystem;

public sealed class OpenGLLightRenderSystem : IRenderSystem
{
    public const int MaxLights = 16;
    private readonly List<Light> _lights = new(MaxLights);
    private static readonly Names[] Slots = Enumerable.Range(0, MaxLights).Select(i => new Names(i)).ToArray();

    // Build uniform names once, outside the per-mesh loop.
    private sealed class Names(int i)
    {
        public readonly string Kind = $"uLights[{i}].kind";
        public readonly string Color = $"uLights[{i}].color";
        public readonly string Direction = $"uLights[{i}].direction";
        public readonly string Position = $"uLights[{i}].position";
        public readonly string Range = $"uLights[{i}].range";
        public readonly string Cone = $"uLights[{i}].cone";
    }

    public int Count => _lights.Count;
    public Type SupportedDrawCommand => typeof(LightCommand);
    public int Priority => 4000;

    public void Render(IReadOnlyList<IDrawCommand> commands, IResourceManager resources)
    {
        _lights.Clear();
        foreach (var command in commands)
        {
            if (command is LightCommand { Light: { Enabled: true, Intensity: > 0 } light })
                _lights.Add(light);
            if (Count == MaxLights) break;
        }
    }

    public void Apply(IShader shader)
    {
        if (!shader.HasUniform("uLightCount")) return;
        shader.SetInt("uLightCount", Count);
        for (int i = 0; i < Count; ++i)
        {
            var names = Slots[i];
            var light = _lights[i];
            shader.SetVector3(names.Color, light.Color * light.Intensity);
            if (light is DirectionLight directional)
            {
                shader.SetInt(names.Kind, 0);
                shader.SetVector3(names.Direction, directional.Direction);
            }
            if (light is PointLight point)
            {
                shader.SetInt(names.Kind, point is SpotLight ? 2 : 1);
                shader.SetVector3(names.Position, point.Position);
                shader.SetFloat(names.Range, MathF.Max(0, point.Range));
            }
            if (light is SpotLight spot)
            {
                float outer = Math.Clamp(spot.OuterAngleDegrees, 0.1f, 90);
                float inner = Math.Clamp(spot.InnerAngleDegrees, 0, outer - 0.1f);
                shader.SetVector2(names.Cone, new Vector2(CosDegrees(outer), CosDegrees(inner)));
                shader.SetVector3(names.Direction, spot.Direction);
            }
        }
    }

    private static float CosDegrees(float degrees) => MathF.Cos(degrees * MathF.PI / 180);
    public void Dispose() => _lights.Clear();
}
