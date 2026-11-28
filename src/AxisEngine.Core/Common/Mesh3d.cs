namespace AxisEngine.Core.Common
{
    public class Mesh3d
    {
        private readonly List<Vertex> _vertices;
        private readonly List<uint> _indices;

        public Vertex[] Vertices => _vertices.ToArray();
        public uint[] Indices => _indices.ToArray();

        public int VerticesCount => _vertices.Count;
        public int IndicesCount => _indices.Count;

        public Mesh3d()
        {
            _vertices = new List<Vertex>();
            _indices = new List<uint>();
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

        #region Index

        public void AddIndex(uint index)
        {
            _indices.Add(index);
        }

        public uint GetIndex(int index)
        {
            if (index < 0 || index > _indices.Count)
                return 0;

            return _indices[index];
        }

        public bool RemoveIndex(uint index)
        {
            return _indices.Remove(index);
        }

        #endregion
    }
}
