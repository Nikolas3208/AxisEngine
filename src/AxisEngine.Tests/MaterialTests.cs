using System.Text.Json;
using AxisEngine.Assets;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend.Resources;
using AxisEngine.OpenGLBackend.Resources.Creators;

namespace AxisEngine.Tests;

internal static partial class Program
{
    private sealed class RecordingShader : IShader
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int Handle => 0;
        public Dictionary<string, object> Values = new();
        public bool HasUniform(string name) => name != "missing";
        public int GetUniformLocation(string name) => HasUniform(name) ? 0 : -1;
        public bool TryGetUniform(string name, out int location) => (location = GetUniformLocation(name)) >= 0;
        public void SetBool(string name, bool value) => Values[name] = value;
        public void SetInt(string name, int value) => Values[name] = value;
        public void SetFloat(string name, float value) => Values[name] = value;
        public void SetVector2(string name, Vector2 value) => Values[name] = value;
        public void SetVector3(string name, Vector3 value) => Values[name] = value;
        public void SetVector4(string name, Vector4 value) => Values[name] = value;
        public void Use() => Values.Clear();
        public void Dispose() { }
    }

    private static void TestMaterial()
    {
        using var assets = new AssetManager(".");
        using var resources = new ResourceManager(assets);
        var data = new MaterialAssetData(new(), new(), [])
        {
            Uniforms = new()
            {
                ["flag"] = true, ["index"] = 3, ["scale"] = 0.5f,
                ["uv"] = new Vector2(1, 2), ["rgb"] = new Vector3(3, 4, 5),
                ["rgba"] = new Vector4(6, 7, 8, 9), ["missing"] = 0
            }
        };
        var copy = JsonSerializer.Deserialize<MaterialAssetData>(JsonSerializer.Serialize(data));
        using var asset = new MaterialAsset("test", "test.material", copy);
        using var material = (OpenGLMaterial)new OpenGLMaterialCreator().Create(asset, resources);
        var shader = new RecordingShader();
        material.SetShader(RenderPass.Forward, shader);
        material.Use(RenderPass.Forward);
        var v = shader.Values;
        Check(v.Count == 6 && v["flag"] is true && v["index"] is 3 && v["scale"] is 0.5f &&
              v["uv"] is Vector2 { Y: 2 } && v["rgb"] is Vector3 { Z: 5 } &&
              v["rgba"] is Vector4 { W: 9 }, "Typed uniforms after JSON roundtrip");
        material.SetUniform("scale", 2f);
        material.RemoveUniform("flag");
        material.Use(RenderPass.Forward);
        Check(v["scale"] is 2f && !v.ContainsKey("flag"), "Replace/remove uniforms");
        Check(!material.TryUse(RenderPass.Shadow, out _), "Missing render pass");
    }
}
