using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Systems
{
    public class DirectionLightSystem : IUpdateSystem
    {
        private readonly IRenderer _renderer;

        public int Priority => 2000;

        public DirectionLightSystem(IRenderer renderer)
        {
            _renderer = renderer;
        }

        private static Vector3 RotationToDirection(Vector3 rotationDegrees)
        {
            float pitch = MathHelp.DegreesToRadians(rotationDegrees.X);
            float yaw = MathHelp.DegreesToRadians(rotationDegrees.Y);

            float cp = MathF.Cos(pitch), sp = MathF.Sin(pitch);
            float cy = MathF.Cos(yaw), sy = MathF.Sin(yaw);

            return new Vector3(
                -cp * sy,
                 sp,
                -cp * cy);
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, DirectionLight>();

            foreach (var entity in entities)
            {
                var transform = entityStore.GetComponent<Transform>(entity);
                var directionLight = entityStore.GetComponent<DirectionLight>(entity);

                var direction = RotationToDirection(transform.Rotation);

                _renderer.Add(new DirectionLightCommand(direction, directionLight.Color * directionLight.Intensity));
            }
        }
    }
}
