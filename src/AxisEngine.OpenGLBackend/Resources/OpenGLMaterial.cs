using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Enums;

namespace AxisEngine.OpenGLBackend.Resources;

public class OpenGLMaterial : IMaterial
{
    private readonly Dictionary<RenderPass, IShader> _shaders = new();
    private readonly Dictionary<string, UniformValue> _uniforms = new(StringComparer.Ordinal);
    public IReadOnlyDictionary<string, UniformValue> Uniforms => _uniforms;
    internal bool UsesLighting => _shaders.TryGetValue(RenderPass.Forward, out var shader)
        && shader.HasUniform("uLightCount");
    public Guid Id { get; set; }

    public OpenGLMaterial() : this(Guid.NewGuid()) { }
    public OpenGLMaterial(Guid id) => Id = id;

    public void SetShader(RenderPass renderPass, IShader shader) => _shaders[renderPass] = shader;

    public void SetUniform(string name, UniformValue value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(value);
        _uniforms[name] = value;
    }

    public bool RemoveUniform(string name) => _uniforms.Remove(name);

    public void Use(RenderPass renderPass) => TryUse(renderPass, out _);

    public bool TryUse(RenderPass renderPass, out IShader? shader)
    {
        if (!_shaders.TryGetValue(renderPass, out shader)) return false;
        shader.Use();
        foreach (var (name, value) in _uniforms)
            if (shader.HasUniform(name)) value.Apply(shader, name);
        return true;
    }

    public void Dispose()
    {
        _shaders.Clear();
        _uniforms.Clear();
    }
}
