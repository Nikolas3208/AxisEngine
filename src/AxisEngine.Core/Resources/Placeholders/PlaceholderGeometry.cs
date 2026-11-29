using AxisEngine.Core.Common;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.Resources.Placeholders
{
    public static class PlaceholderGeometry
    {
        // Квадрат 1x1 в плоскости XY, центр в нуле, нормаль +Z
        public static Vertex[] QuadVertices() => new[]
        {
            new Vertex(new Vector3(-0.5f, -0.5f, 0f), new Vector3(0f, 0f, 1f), new Vector2(0f, 0f)),
            new Vertex(new Vector3(0.5f, -0.5f, 0f), new Vector3(0f, 0f, 1f), new Vector2(1f, 0f)),
            new Vertex(new Vector3(0.5f,  0.5f, 0f), new Vector3(0f, 0f, 1f), new Vector2(1f, 1f)),
            new Vertex(new Vector3(-0.5f,  0.5f, 0f), new Vector3(0f, 0f, 1f), new Vector2(0f, 1f))
        };

        public static uint[] QuadIndices() => new uint[] { 0, 1, 2, 2, 3, 0 }; // CCW
    }
}
