using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Resources;
using AxisEngine.Mathematics;

namespace AxisEngine.OpenGLBackend.Resources.Creators
{
    public class OpenGLMeshCreator : IResourceCreator
    {
        public Type SupportedType => typeof(MeshAsset);

        public IResource Create(IAsset asset, IResourceManager resourceManager)
        {
            if (asset is not MeshAsset meshAsset)
                throw new Exception($"Filed to create Mesh. Asset is not {nameof(MeshAsset)}");

            IGpuMesh mesh = new OpenGLMesh(asset.Id);

            var data = meshAsset.MeshData;

            IVertexBuffer vertexBuffer = new OpenGLVertexBuffer(data.Vertices);
            IIndexBuffer indexBuffer = new OpenGLIndexBuffer(data.Indices);

            mesh.SetIndexBuffer(indexBuffer);
            mesh.AddVertexBuffer(vertexBuffer, new VertexBufferLayout(new VertexBufferElement(0, 3, Vertex.SizeInByte, 0),
                new VertexBufferElement(1, 3, Vertex.SizeInByte, Vector3.SizeInByte),
                new VertexBufferElement(2, 2, Vertex.SizeInByte, Vector3.SizeInByte * 2)));

            mesh.AddSubMeshRange(data.SubMeshes);

            return mesh;
        }
    }
}
