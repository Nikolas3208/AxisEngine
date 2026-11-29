using AxisEngine.Core.Assets.Abstractions;
using System.Text.Json.Serialization;

namespace AxisEngine.Core.Graphics.Assets
{
    public struct ShaderAssetData : IAssetData
    {
        [JsonIgnore]
        public string VertSource { get; private set; }

        [JsonIgnore]
        public string FragSource { get; private set; }

        [JsonIgnore]
        public string? GeomSource { get; private set; }

        [JsonPropertyName("dependence")]
        public Guid[] Dependences => Array.Empty<Guid>();

        public ShaderAssetData()
        {
            VertSource = string.Empty;
            FragSource = string.Empty;
        }

        public ShaderAssetData(string vertSource, string fragSource)
        {
            VertSource = vertSource;
            FragSource = fragSource;
        }

        public ShaderAssetData(string vertSource, string fragSource, string geomSource)
        {
            VertSource = vertSource;
            FragSource = fragSource;
            GeomSource = geomSource;
        }
    }
}
