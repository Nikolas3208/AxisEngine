using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface IGpuMesh : IBuffer, IResource
    {
        public int VerticesCount { get; }
        public int IndicesCount { get; }

        public IReadOnlyList<SubMesh> SubMeshes { get; }

        public void AddVertexBuffer(IVertexBuffer buffer, VertexBufferLayout vertexBufferLayout);
        public void SetIndexBuffer(IIndexBuffer buffer);

        public void AddSubMeshRange(SubMesh[] subMeshes);
    }
}
