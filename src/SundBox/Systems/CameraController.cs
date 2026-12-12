using AxisEngine;
using AxisEngine.Core.Common;
using AxisEngine.Core.ECS.Components;
using AxisEngine.ECS;

namespace SundBox.Systems
{
    public class CameraController : IUpdateSystem
    {
        public int Priority => 100;


        private const float _cameraSpeed = 80.5f;
        private const float _sensitivity = 0.2f;

        public CameraController()
        {
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, CameraComponent>();

            foreach (var entity in entities)
            {
                var transform = entityStore.GetComponent<Transform>(entity);
                var camera = entityStore.GetComponent<CameraComponent>(entity);

                if (Input.IsKeyDown(KeyCode.LeftCtrl))
                {
                    if (Input.IsKeyDown(KeyCode.W))
                    {
                        transform.Position += camera.Front * _cameraSpeed * Time.DeltaTime;
                    }
                    if (Input.IsKeyDown(KeyCode.S))
                    {
                        transform.Position -= camera.Front * _cameraSpeed * Time.DeltaTime;
                    }
                    if (Input.IsKeyDown(KeyCode.A))
                    {
                        transform.Position -= camera.Right * _cameraSpeed * Time.DeltaTime;
                    }
                    if (Input.IsKeyDown(KeyCode.D))
                    {
                        transform.Position += camera.Right * _cameraSpeed * Time.DeltaTime;
                    }
                    if (Input.IsKeyDown(KeyCode.Space))
                    {
                        transform.Position += camera.Up * _cameraSpeed * Time.DeltaTime;
                    }
                    if (Input.IsKeyDown(KeyCode.LeftShift))
                    {
                        transform.Position -= camera.Up * _cameraSpeed * Time.DeltaTime;
                    }

                    var mouseDelta = Input.GetMousePositionDelta();

                    transform.Rotation += new AxisEngine.Mathematics.Vector3(-mouseDelta.Y * _sensitivity, mouseDelta.X * _sensitivity, 0);
                }
            }
        }
    }
}
