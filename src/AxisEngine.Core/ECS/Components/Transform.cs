using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Components
{
    public class Transform : IComponent
    {
        private bool _update = true;

        private Vector3 _position;
        private Vector3 _rotation;
        private Vector3 _scale;

        private Matrix4 _model;

        public Vector3 Position { get => _position; set { _position = value; _update = true; } }
        public Vector3 Rotation { get => _rotation; set { _rotation = value; _update = true; } }
        public Vector3 Scale { get => _scale; set { _scale = value; _update = true; } }

        public Transform()
        {
            Position = Vector3.Zero;
            Rotation = Vector3.Zero;
            Scale = Vector3.One;
        }

        public Matrix4 GetModel()
        {
            if(_update)
            {
                _model = Matrix4.Identity *
                    Matrix4.CreateScale(_scale) *
                    Matrix4.CreateRotationX(MathHelp.DegreesToRadians(_rotation.X)) *
                    Matrix4.CreateRotationY(MathHelp.DegreesToRadians(_rotation.Y)) *
                    Matrix4.CreateRotationZ(MathHelp.DegreesToRadians(_rotation.Z)) *
                    Matrix4.CreateTranslation(_position);

                _update = false;
            }

            return _model;
        }
    }
}
