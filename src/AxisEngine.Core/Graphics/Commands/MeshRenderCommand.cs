using AxisEngine.Core.Graphics.Abstractions.Renderer;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct MeshRenderCommand : IDrawCommand
    {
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
