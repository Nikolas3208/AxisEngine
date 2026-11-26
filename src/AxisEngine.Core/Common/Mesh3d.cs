namespace AxisEngine.Core.Common
{
    public class Mesh3d
    {
        private readonly List<Vertex> _vertices;
        private readonly List<int> _indices;

        public int VerticesCount => _vertices.Count;
        public int IndicesCount => _indices.Count;

        public Mesh3d()
        {
            _vertices = new List<Vertex>();
            _indices = new List<int>();
        }

        #region Vertex
        public void AddVertex(Vertex vertex)
        {
            _vertices.Add(vertex);
        }

        public Vertex GetVertex(int index)
        {
            if (index < 0 || index > _vertices.Count)
                return default(Vertex);

            return _vertices[index];
        }

        public bool RemoveVertex(Vertex vertex)
        {
            return _vertices.Remove(vertex);
        }

        #endregion
    }
}
