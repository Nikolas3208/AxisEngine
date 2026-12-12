using AxisEngine.Mathematics;

namespace AxisEngine.Core.Graphics.Datas
{
    public struct CameraData
    {
        public const int SizeInByte = 144;

        public Matrix4 Projection { get; }
        public Matrix4 View { get; }
        public Vector3 CameraPos { get; }
        private int _cameraPosOffset;

        public CameraData(Matrix4 projection, Matrix4 view, Vector3 cameraPos)
        {
            Projection = projection;
            View = view;
            CameraPos = cameraPos;
        }
    }
}
