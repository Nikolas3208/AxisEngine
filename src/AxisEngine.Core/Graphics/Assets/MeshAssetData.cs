using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using System.Text.Json.Serialization;

namespace AxisEngine.Core.Graphics.Assets
{
    public struct MeshAssetData : IAssetData
    {
        [JsonIgnore]
        public Vertex[] Vertices { get; }

        [JsonIgnore]
        public uint[] Indices { get; }

        [JsonIgnore]
        public SubMesh[] SubMeshes { get; }

        public Guid[] Dependences => Array.Empty<Guid>();

        public MeshAssetData(List<Vertex> vertices, List<uint> indices, List<SubMesh> subMeshes)
        {
            Vertices = vertices.ToArray();
            Indices = indices.ToArray();
            SubMeshes = subMeshes.ToArray();
        }
    }
}
