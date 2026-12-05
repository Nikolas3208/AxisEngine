using AxisEngine.Core.ECS.Components;
using AxisEngine.ECS;

namespace AxisEngine.Core.ECS.Systems
{
    public class CameraResizeSystem : IResizeSystem
    {
        public void Resize(IEntityStore entityStore, int width, int height)
        {
            var entities = entityStore.GetComponents<CameraComponent>();

            foreach(var entity in entities)
            {
                var camera = entityStore.GetComponent<CameraComponent>(entity);

                camera.Resize(width, height);
            }
        }
    }
}
