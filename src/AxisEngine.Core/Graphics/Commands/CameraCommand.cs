using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Commands
{
    public struct CameraCommand : IDrawCommand
    {
        public Matrix4 Projection { get; }
        public Matrix4 View { get; }
        public Vector3 CameraPos { get; }

        public CameraCommand(Matrix4 projection, Matrix4 view, Vector3 cameraPos)
        {
            Projection = projection;
            View = view;
            CameraPos = cameraPos;
        }
    }
}
