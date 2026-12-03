using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct MeshRenderCommand : IDrawCommand
    {
        public Guid MeshId { get; } 
        public Guid MaterailId { get; } 

        public Matrix4 Model { get; }

        public MeshRenderCommand()
        {
            MeshId = Guid.Empty;
            MaterailId = Guid.Empty;
        }

        public MeshRenderCommand(Guid meshId, Guid materialId, Matrix4 model)
        {
            MeshId = meshId;
            MaterailId = materialId;
            Model = model;
        }
    }
}
