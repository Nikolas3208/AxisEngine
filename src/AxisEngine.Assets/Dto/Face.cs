namespace AxisEngine.Assets.Dto
{
    public struct Face
    {
        public FaceType FaceType { get; }
        public int Position { get; }
        public int TexCoord { get; }
        public int Normal { get; }
        public bool IsTriangle { get; }

        public Face(FaceType faceType, int position, int texCoord, int normal, bool isTriangle)
        {
            FaceType = faceType;
            Position = position;
            TexCoord = texCoord;
            Normal = normal;
            IsTriangle = isTriangle;
        }
    }
}
