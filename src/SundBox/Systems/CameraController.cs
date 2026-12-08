using AxisEngine.Core.Common;
using AxisEngine.Core.ECS.Components;
using AxisEngine.ECS;

namespace SundBox.Systems
{
    public class CameraController : IUpdateSystem
    {
        private const float _cameraSpeed = 80.5f;
        private const float _sensitivity = 0.2f;

        private readonly IInput _input;

        public CameraController(IInput input)
        {
            _input = input;
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, CameraComponent>();

            foreach (var entity in entities)
            {
                var transform = entityStore.GetComponent<Transform>(entity);
                var camera = entityStore.GetComponent<CameraComponent>(entity);

                if (_input.IsKeyDown(KeyCode.LeftCtrl))
                {
                    if (_input.IsKeyDown(KeyCode.W))
                    {
                        transform.Position += camera.Front * _cameraSpeed * SundBoxAppliction.DeltaTime;
                    }
                    if (_input.IsKeyDown(KeyCode.S))
                    {
                        transform.Position -= camera.Front * _cameraSpeed * SundBoxAppliction.DeltaTime;
                    }
                    if (_input.IsKeyDown(KeyCode.A))
                    {
                        transform.Position -= camera.Right * _cameraSpeed * SundBoxAppliction.DeltaTime;
                    }
                    if (_input.IsKeyDown(KeyCode.D))
                    {
                        transform.Position += camera.Right * _cameraSpeed * SundBoxAppliction.DeltaTime;
                    }
                    if (_input.IsKeyDown(KeyCode.Space))
                    {
                        transform.Position += camera.Up * _cameraSpeed * SundBoxAppliction.DeltaTime;
                    }
                    if (_input.IsKeyDown(KeyCode.LeftShift))
                    {
                        transform.Position -= camera.Up * _cameraSpeed * SundBoxAppliction.DeltaTime;
                    }

                    var mouseDelta = _input.GetMousePositionDelta();

                    transform.Rotation += new AxisEngine.Mathematics.Vector3(-mouseDelta.Y * _sensitivity, mouseDelta.X * _sensitivity, 0);
                }
            }
        }
    }
}
