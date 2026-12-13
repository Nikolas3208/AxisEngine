using System.Text.Json.Serialization;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(BoolValue), "bool")]
[JsonDerivedType(typeof(IntValue), "int")]
[JsonDerivedType(typeof(FloatValue), "float")]
[JsonDerivedType(typeof(Vector2Value), "vec2")]
[JsonDerivedType(typeof(Vector3Value), "vec3")]
[JsonDerivedType(typeof(Vector4Value), "vec4")]
public abstract record UniformValue
{
    public abstract void Apply(IShader shader, string name);

    public static implicit operator UniformValue(bool value) => new BoolValue(value);

    public sealed record BoolValue([property: JsonPropertyName("value")] bool Value) : UniformValue
    {
        public override void Apply(IShader shader, string name) => shader.SetBool(name, Value);
    }

    public static implicit operator UniformValue(int value) => new IntValue(value);

    public sealed record IntValue([property: JsonPropertyName("value")] int Value) : UniformValue
    {
        public override void Apply(IShader shader, string name) => shader.SetInt(name, Value);
    }

    public static implicit operator UniformValue(float value) => new FloatValue(value);

    public sealed record FloatValue([property: JsonPropertyName("value")] float Value) : UniformValue
    {
        public override void Apply(IShader shader, string name) => shader.SetFloat(name, Value);
    }

    public static implicit operator UniformValue(Vector2 value) => new Vector2Value(value);

    public sealed record Vector2Value([property: JsonPropertyName("value")] Vector2 Value) : UniformValue
    {
        public override void Apply(IShader shader, string name) => shader.SetVector2(name, Value);
    }

    public static implicit operator UniformValue(Vector3 value) => new Vector3Value(value);

    public sealed record Vector3Value([property: JsonPropertyName("value")] Vector3 Value) : UniformValue
    {
        public override void Apply(IShader shader, string name) => shader.SetVector3(name, Value);
    }

    public static implicit operator UniformValue(Vector4 value) => new Vector4Value(value);

    public sealed record Vector4Value([property: JsonPropertyName("value")] Vector4 Value) : UniformValue
    {
        public override void Apply(IShader shader, string name) => shader.SetVector4(name, Value);
    }
}
