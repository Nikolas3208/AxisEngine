using AxisEngine.Core.Graphics.Abstractions.Renderer;
using System.Numerics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct MeshRenderCommand : IDrawCommand
    {
        public Matrix4x4 Model { get; init; } = Matrix4x4.Identity;
        public Matrix4x4 ViewProjection { get; init; } = Matrix4x4.Identity;
        public Guid MeshId { get; } 
        public Guid MaterailId { get; } 

        public MeshRenderCommand()
        {
            MeshId = Guid.Empty;
            MaterailId = Guid.Empty;
        }

        public MeshRenderCommand(Guid meshId, Guid materialId)
        {
            MeshId = meshId;
            MaterailId = materialId;
        }
    }
}
