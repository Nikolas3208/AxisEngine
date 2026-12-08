using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct MeshRenderCommand : IDrawCommand
    {
        public Guid MeshId { get; } 
        public Dictionary<string, Guid> Materials { get; }

        public Matrix4 Model { get; }

        public MeshRenderCommand()
        {
            MeshId = Guid.Empty;
            Materials = new Dictionary<string, Guid>();
            Model = Matrix4.Identity;
        }

        public MeshRenderCommand(Guid meshId, Matrix4 model)
        {
            MeshId = meshId;
            Materials = new Dictionary<string, Guid>();
            Model = model;
        }

        public MeshRenderCommand(Guid meshId, Dictionary<string, Guid> materials, Matrix4 model)
        {
            MeshId = meshId;
            Materials = materials;
            Model = model;
        }
    }
}
