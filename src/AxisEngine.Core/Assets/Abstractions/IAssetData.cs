using AxisEngine.Core.Graphics.Assets;
using System.Text.Json.Serialization;

namespace AxisEngine.Core.Assets.Abstractions
{
    [JsonDerivedType(typeof(NoneAssetData), typeDiscriminator: "noneData")]
    [JsonDerivedType(typeof(Texture2DAssetData), typeDiscriminator: "texture2D")]
    [JsonDerivedType(typeof(ShaderAssetData), typeDiscriminator: "shader")]
    [JsonDerivedType(typeof(MaterialAssetData), typeDiscriminator:"material")]
    [JsonDerivedType(typeof(MeshAssetData), typeDiscriminator:"mesh")]
    public interface IAssetData
    {
        [JsonPropertyName("dependences")]
        public Guid[] Dependences { get; }
    }
}
