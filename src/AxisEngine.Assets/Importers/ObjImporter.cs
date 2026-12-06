using AxisEngine.Assets.Dto;
using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Mathematics;
using System.ComponentModel.Design;
using System.Globalization;

namespace AxisEngine.Assets.Importers
{
    public class ObjImporter : IAssetImporter
    {
        private List<Vertex> _vertices;
        private List<uint> _indices;

        private List<Vector3> _position;
        private List<Vector3> _normal;
        private List<Vector2> _texCoord;
        private List<Face> _faces;

        private Dictionary<Vertex, int> _verticesKey;

        public ObjImporter()
        {
            _vertices = new List<Vertex>();
            _indices = new List<uint>();

            _position = new List<Vector3>();
            _normal = new List<Vector3>();
            _texCoord = new List<Vector2>();
            _faces = new List<Face>();

            _verticesKey = new Dictionary<Vertex, int>();
        }

        public string[] SupportedAssets => [".obj"];

        public async Task<IAsset> Import(MetaData metaData)
        {
            if (!File.Exists(metaData.FilePath))
                throw new FileNotFoundException();

            _vertices.Clear();
            _indices.Clear();
            _verticesKey.Clear();

            _position.Clear();
            _normal.Clear();
            _texCoord.Clear();

            foreach (var line in File.ReadLines(metaData.FilePath))
            {
                var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;

                switch (parts[0])
                {
                    case "o":
                        break;

                    case "v":
                        _position.Add(ParseToVector3(parts));
                        break;

                    case "vt":
                        _texCoord.Add(ParseToVector2(parts));
                        break;

                    case "vn":
                        _normal.Add(ParseToVector3(parts));
                        break;

                    case "f":
                        _faces.AddRange(ParseFace(parts));
                        break;

                    case "mtllib":
                        break;

                    case "usemtl":
                        break;
                }
            }

            var newFaces = new List<Face>();

            for (int i = 0; i < _faces.Count; i++)
            {
                Face face = _faces[i];

                if (face.IsTriangle)
                {
                    newFaces.Add(_faces[i]);
                    continue;
                }

                if (_faces.Count - 3 == i)
                    break;

                newFaces.Add(_faces[i]);
                newFaces.Add(_faces[i + 1]);
                newFaces.Add(_faces[i + 2]);
                newFaces.Add(_faces[i]);
                newFaces.Add(_faces[i + 2]);
                newFaces.Add(_faces[i + 3]);

                i += 3;
            }


            for (int i = 0; i < newFaces.Count; i++)
            {
                Face face = newFaces[i];

                var vertex = new Vertex();

                switch(face.FaceType)
                {
                    case FaceType.Position:
                        vertex = new Vertex(_position[face.Position]);
                        break;
                    case FaceType.PositionNormal:
                        vertex = new Vertex(_position[face.Position], _normal[face.Normal]);
                        break;
                    case FaceType.PositionTexCoord:
                        vertex = new Vertex(_position[face.Position], _texCoord[face.TexCoord]);
                        break;
                    case FaceType.PositionTexCoordNormal:
                        vertex = new Vertex(_position[face.Position], _normal[face.Normal], _texCoord[face.TexCoord]);
                        break;
                }

                if (!_verticesKey.TryGetValue(vertex, out int index))
                {
                    index = _vertices.Count;
                    _vertices.Add(vertex);
                    _verticesKey[vertex] = index;
                }

                _indices.Add((uint)index);
            }

            return new MeshAsset(metaData.Id, metaData.Name, metaData.FilePath, new MeshAssetData(_vertices, _indices));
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

        private List<Face> ParseFace(string[] values)
        {
            bool isTriangle = true;

            if (values.Length == 5)
                isTriangle = false;

            var faces = new List<Face>();

            foreach(var facesString in values)
            {
                if (facesString == "f")
                    continue;

                FaceType faceType = FaceType.None;

                var faceString = facesString.Split('/');


                
                int texCoord = 0;// int.Parse(faceString[1]);
                int normal = 0;// int.Parse(faceString[2]);

                if (string.IsNullOrEmpty(faceString[0]))
                    throw new Exception("Filed pars face.");

                int position = int.Parse(faceString[0]) - 1;

                if (string.IsNullOrEmpty(faceString[1]))
                    faceType = FaceType.PositionNormal;
                else
                {
                    texCoord = int.Parse(faceString[1]) - 1;
                }
                if(string.IsNullOrEmpty(faceString[2]) && faceType == FaceType.PositionNormal)
                {
                    faceType = FaceType.Position;
                }
                else if (string.IsNullOrEmpty(faceString[2]))
                    faceType = FaceType.PositionTexCoord;
                else 
                {
                    normal = int.Parse(faceString[2]) - 1;
                }

                if (faceType == FaceType.None)
                    faceType = FaceType.PositionTexCoordNormal;

                faces.Add(new Face(faceType, position, texCoord, normal, isTriangle));
            }

            //for(int i = 1; i < values.Length; i++)
            //{
            //    var faceStrings = values[i].Split('/');

            //    foreach (var face in faceStrings)
            //    {
            //        faces.Add(int.Parse(face) - 1);
            //    }
            //}

            return faces;
        }
    }
}
