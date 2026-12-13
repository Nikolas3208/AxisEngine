using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Enums;
using System.Text.Json.Serialization;

namespace AxisEngine.Core.Graphics.Assets
{
    public struct MaterialAssetData : IAssetData
    {
        [JsonPropertyName("shaders")]
        public Dictionary<RenderPass, Guid> Shaders { get; init; }

        [JsonPropertyName("textures")]
        public Dictionary<string, Guid> Textures { get; init; }

        [JsonPropertyName("uniforms")]
        public Dictionary<string, UniformValue>? Uniforms { get; init; }

        [JsonPropertyName("dependences")]
        public Guid[] Dependences { get; init; }

        public MaterialAssetData(Dictionary<RenderPass, Guid> shaders, Dictionary<string, Guid> textures, Guid[] dependence)
        {
            Shaders = shaders;
            Textures = textures;
            Dependences = dependence;
        }
    }
}
