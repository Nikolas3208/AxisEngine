using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Mathematics;
using System.Globalization;

namespace AxisEngine.Assets.Importers
{
    public class ObjImporter : IAssetImporter
    {
        public string[] SupportedAssets => [".obj"];

        public async Task<IAsset> Import(MetaData metaData)
        {
            if (!File.Exists(metaData.FilePath))
                throw new FileNotFoundException();

            List<Vertex> vertices = new List<Vertex>();
            List<uint> indices = new List<uint>();

            List<Vector3> positions = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> texCoords = new List<Vector2>();

            List<int> faces = new List<int>();

            Dictionary<Vertex, int> verticesKeys = new Dictionary<Vertex, int>();

            foreach (var line in File.ReadLines(metaData.FilePath))
            {
                var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;

                switch (parts[0])
                {
                    case "o":
                        break;

                    case "v":
                        positions.Add(ParseToVector3(parts));
                        break;

                    case "vt":
                        texCoords.Add(ParseToVector2(parts));
                        break;

                    case "vn":
                        normals.Add(ParseToVector3(parts));
                        break;

                    case "f":
                        faces.AddRange(ParseFace(parts));
                        break;

                    case "mtllib":
                        break;

                    case "usemtl":
                        break;
                }
            }


            for(int i = 0; i < faces.Count; i += 3)
{
                var vertex = new Vertex(positions[faces[i]], normals[faces[i + 2]], texCoords[faces[i + 1]]);

                if (!verticesKeys.TryGetValue(vertex, out int index))
                {
                    index = vertices.Count;
                    vertices.Add(vertex);
                    verticesKeys[vertex] = index;
                }

                indices.Add((uint)index);
            }

            return new MeshAsset(metaData.Id, metaData.Name, metaData.FilePath, new MeshAssetData(vertices, indices));
        }

        private Vector3 ParseToVector3(string[] values)
        {
            if (values.Length < 4)
                return Vector3.Zero;

            float x = float.Parse(values[1], CultureInfo.InvariantCulture);
            float y = float.Parse(values[2], CultureInfo.InvariantCulture);
            float z = float.Parse(values[3], CultureInfo.InvariantCulture);

            return new Vector3(x, y, z);
        }

        private Vector2 ParseToVector2(string[] values)
        {
            if (values.Length < 3)
                return Vector2.Zero;

            float x = float.Parse(values[1], CultureInfo.InvariantCulture);
            float y = float.Parse(values[2], CultureInfo.InvariantCulture);

            return new Vector2(x, y);
        }

        private List<int> ParseFace(string[] values)
        {
            var faces = new List<int>();

            for(int i = 1; i < values.Length; i++)
            {
                var faceStrings = values[i].Split('/');

                foreach (var face in faceStrings)
                {
                    faces.Add(int.Parse(face) - 1);
                }
            }

            return faces;
        }
    }
}
