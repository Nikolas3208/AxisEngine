using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.ECS;

namespace AxisEngine.Core.ECS.Systems
{
    public class CameraSystem : IUpdateSystem
    {
        private readonly IRenderer _renderer;

        public CameraSystem(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, CameraComponent>();

            foreach(var entity in entities)
            {
                var transform = entityStore.GetComponent<Transform>(entity);
                var camera = entityStore.GetComponent<CameraComponent>(entity);

                camera.Yaw = transform.Rotation.Y;
                camera.Pitch = transform.Rotation.X;

                _renderer.Add(new CameraCommand(camera.GetProjectionMatrix(), 
                    camera.GetView(transform.Position), 
                    transform.Position));
            }
        }
    }
}
