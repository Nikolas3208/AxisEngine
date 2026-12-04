using AxisEngine.ECS;

namespace AxisEngine.Core.ECS.Components
{
    public class MeshRender : IComponent
    {
        public Guid Mesh { get; set; }
        public Guid Material { get; set; }

        public MeshRender()
        {
            Mesh = Guid.Empty;
            Material = Guid.Empty;
        }
    }
}
