using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Components
{
    public class CameraComponent : IComponent
    {
        private Vector3 _up;
        private Vector3 _front;
        private Vector3 _right;

        private float _pitch;
        private float _yaw = -MathHelp.PiOver2;

        private float _fov = MathHelp.PiOver2;

        private bool _updateVectors = true;

        public float AspectRatio { private get; set; }

        public Vector3 Up => _up;
        public Vector3 Front => _front;
        public Vector3 Right => _right;

        public float Pitch
        {
            get => MathHelp.RadiansToDegrees(_pitch);
            set
            {
                float angle = MathHelp.Clamp(value, -89, 89);
                _pitch = MathHelp.DegreesToRadians(angle);
                _updateVectors = true;
            }
        }

        public float Yaw
        {
            get => MathHelp.RadiansToDegrees(_yaw);
            set
            {
                _yaw = MathHelp.DegreesToRadians(value);
                _updateVectors = true;
            }
        }

        public float Fov
        {
            get => MathHelp.RadiansToDegrees(_fov);
            set
            {
                float angle = MathHelp.Clamp(value, 1f, 90f);
                _fov = MathHelp.DegreesToRadians(angle);
            }
        }

        public CameraComponent(float aspectRatio)
        {
            AspectRatio = aspectRatio;
        }

        private void UpdateVectors()
        {
            _front.X = MathF.Cos(_pitch) * MathF.Cos(_yaw);
            _front.Y = MathF.Sin(_pitch);
            _front.Z = MathF.Cos(_pitch) * MathF.Sin(_yaw);

            _front = Vector3.Normalize(_front);

            _right = Vector3.Normalize(Vector3.Cross(_front, Vector3.UnitY));
            _up = Vector3.Normalize(Vector3.Cross(_right, _front));
        }

        public void UpdateRotation(Vector3 rotation)
        {
            Yaw = rotation.Y;
            Pitch = rotation.X;
        }

        public Matrix4 GetView(Vector3 position)
        {
            if (_updateVectors)
                UpdateVectors();

            return Matrix4.LookAt(position, position + _front, _up);
        }

        public Matrix4 GetProjectionMatrix()
        {
            return Matrix4.CreatePerspectiveFieldOfView(_fov, AspectRatio, 0.1f, 10000f);
        }

        public void Resize(int width, int height)
        {
            AspectRatio = (float)width / (float)height;
        }
    }
}
