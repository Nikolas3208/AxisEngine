using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.ECS;

namespace AxisEngine.Core.ECS.Systems
{
    public class MeshRenderSystem : IUpdateSystem
    {
        private IRenderer _renderer;

        public int Priority => 5000;


        public MeshRenderSystem(IRenderer renderer)
        {
            _renderer = renderer;   
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, MeshRender>();

            foreach(var entity in entities)
            {
                var transorm = entityStore.GetComponent<Transform>(entity);
                var meshRender = entityStore.GetComponent<MeshRender>(entity);

                _renderer.Add(new MeshRenderCommand(meshRender.Mesh, meshRender.Materials ,transorm.GetModel()));
            }
        }
    }
}
