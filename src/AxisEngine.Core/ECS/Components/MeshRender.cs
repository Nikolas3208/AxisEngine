using AxisEngine.ECS;

namespace AxisEngine.Core.ECS.Components
{
    public class MeshRender : IComponent
    {
        public Guid Mesh { get; set; }
        public Dictionary<string, Guid> Materials;

        public MeshRender()
        {
            Mesh = Guid.Empty;
            Materials = new Dictionary<string, Guid>();
        }
    }
}