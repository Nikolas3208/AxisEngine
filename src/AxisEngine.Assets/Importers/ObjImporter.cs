using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Mathematics;
using System.Globalization;

namespace AxisEngine.Assets.Importers
{
    public class ObjImporter : IAssetImporter
    {
        private const int Missing = -1;

        public string[] SupportedAssets => [".obj"];

        public async Task<IAsset> Import(MetaData metaData)
        {
            if (!File.Exists(metaData.FilePath))
                throw new FileNotFoundException("OBJ file not found.", metaData.FilePath);

            // Всё состояние живёт в этом объекте и создаётся заново на каждый импорт.
            var state = new ParseState(metaData.Name);

            foreach (var line in await File.ReadAllLinesAsync(metaData.FilePath))
                ParseLine(line, state);

            state.CloseSubMesh();

            var meshData = new MeshAssetData(state.Vertices, state.Indices, state.SubMeshes);
            return new MeshAsset(metaData.Id, metaData.Name, metaData.FilePath, meshData);
        }

        // ---------------------------------------------------------------- разбор строк

        private static void ParseLine(string line, ParseState state)
        {
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return;

            switch (parts[0])
            {
                case "v":
                    state.Positions.Add(ParseVector3(parts));
                    break;

                case "vt":
                    state.TexCoords.Add(ParseVector2(parts));
                    break;

                case "vn":
                    state.Normals.Add(ParseVector3(parts));
                    break;

                case "f":
                    ParseFace(parts, state);
                    break;

                case "o":
                case "g":
                    state.SetCurrentName(ReadName(parts));
                    break;

                case "usemtl":
                    state.CurrentMaterial = ReadName(parts);
                    break;

                    // mtllib, s, комментарии и всё остальное пока игнорируется
            }
        }

        private static string ReadName(string[] parts)
        {
            return parts.Length > 1
                ? string.Join(' ', parts, 1, parts.Length - 1)
                : string.Empty;
        }

        private static Vector3 ParseVector3(string[] parts)
        {
            if (parts.Length < 4)
                return Vector3.Zero;

            return new Vector3(ParseFloat(parts[1]), ParseFloat(parts[2]), ParseFloat(parts[3]));
        }

        private static Vector2 ParseVector2(string[] parts)
        {
            if (parts.Length < 3)
                return Vector2.Zero;

            return new Vector2(ParseFloat(parts[1]), ParseFloat(parts[2]));
        }

        private static float ParseFloat(string value)
        {
            return float.Parse(value, CultureInfo.InvariantCulture);
        }

        // ---------------------------------------------------------------- грани

        /// <summary>
        /// Разбирает строку "f" и сразу триангулирует её веером от первой вершины:
        /// грань из n вершин даёт n - 2 треугольника (p0, p1, p2), (p0, p2, p3), ...
        /// Работает для выпуклых многоугольников.
        /// </summary>
        private static void ParseFace(string[] parts, ParseState state)
        {
            int vertexCount = parts.Length - 1;
            if (vertexCount < 3)
                return;

            var faceVertices = new FaceVertex[vertexCount];
            for (int i = 0; i < vertexCount; i++)
                faceVertices[i] = ParseFaceVertex(parts[i + 1], state);

            state.BeginFace();

            for (int i = 1; i < vertexCount - 1; i++)
            {
                state.AddIndexFor(faceVertices[0]);
                state.AddIndexFor(faceVertices[i]);
                state.AddIndexFor(faceVertices[i + 1]);
            }
        }

        /// <summary>
        /// Разбирает одну вершину грани: "v", "v/vt", "v//vn" или "v/vt/vn".
        /// </summary>
        private static FaceVertex ParseFaceVertex(string token, ParseState state)
        {
            var fields = token.Split('/');

            int position = ResolveIndex(fields[0], state.Positions.Count);
            int texCoord = fields.Length > 1 ? ResolveIndex(fields[1], state.TexCoords.Count) : Missing;
            int normal = fields.Length > 2 ? ResolveIndex(fields[2], state.Normals.Count) : Missing;

            if (position == Missing)
                throw new FormatException($"Face vertex '{token}' has no position index.");

            return new FaceVertex(position, texCoord, normal);
        }

        /// <summary>
        /// Индексы в OBJ начинаются с 1, отрицательные считаются с конца уже прочитанного списка.
        /// Пустое поле означает, что данных нет (Missing).
        /// </summary>
        private static int ResolveIndex(string field, int count)
        {
            if (string.IsNullOrEmpty(field))
                return Missing;

            int index = int.Parse(field, CultureInfo.InvariantCulture);
            int resolved = index > 0 ? index - 1 : count + index;

            if (index == 0 || resolved < 0 || resolved >= count)
                throw new FormatException($"Face index '{field}' is out of range (available: {count}).");

            return resolved;
        }

        // ---------------------------------------------------------------- вспомогательные типы

        private readonly record struct FaceVertex(int Position, int TexCoord, int Normal);

        private sealed class ParseState
        {
            private readonly string _defaultName;
            private readonly Dictionary<Vertex, uint> _vertexLookup = new();

            // Открытый (ещё не закрытый) подмеш.
            private bool _hasOpenSubMesh;
            private string _openName = string.Empty;
            private string _openMaterial = string.Empty;
            private int _openStart;

            public ParseState(string defaultName)
            {
                _defaultName = defaultName;
                CurrentName = defaultName;
            }

            public List<Vector3> Positions { get; } = new();
            public List<Vector3> Normals { get; } = new();
            public List<Vector2> TexCoords { get; } = new();

            public List<Vertex> Vertices { get; } = new();
            public List<uint> Indices { get; } = new();
            public List<SubMesh> SubMeshes { get; } = new();

            public string CurrentName { get; private set; }
            public string CurrentMaterial { get; set; } = string.Empty;

            public void SetCurrentName(string name)
            {
                CurrentName = name.Length > 0 ? name : _defaultName;
            }

            /// <summary>
            /// Вызывается перед добавлением индексов новой грани. Если имя или материал
            /// изменились с прошлой грани, закрывает предыдущий подмеш и открывает новый.
            /// Подмеш без граней так никогда не появляется.
            /// </summary>
            public void BeginFace()
            {
                if (_hasOpenSubMesh && _openName == CurrentName && _openMaterial == CurrentMaterial)
                    return;

                CloseSubMesh();

                _openName = CurrentName;
                _openMaterial = CurrentMaterial;
                _openStart = Indices.Count;
                _hasOpenSubMesh = true;
            }

            public void CloseSubMesh()
            {
                if (!_hasOpenSubMesh)
                    return;

                SubMeshes.Add(new SubMesh(_openName, _openMaterial, _openStart, Indices.Count - _openStart));
                _hasOpenSubMesh = false;
            }

            /// <summary>
            /// Добавляет в общий буфер индексов индекс вершины. Одинаковые вершины
            /// (позиция + нормаль + UV) во всём файле используют одну запись.
            /// </summary>
            public void AddIndexFor(FaceVertex faceVertex)
            {
                var vertex = CreateVertex(faceVertex);

                if (!_vertexLookup.TryGetValue(vertex, out uint index))
                {
                    index = (uint)Vertices.Count;
                    Vertices.Add(vertex);
                    _vertexLookup[vertex] = index;
                }

                Indices.Add(index);
            }

            private Vertex CreateVertex(FaceVertex faceVertex)
            {
                var position = Positions[faceVertex.Position];
                bool hasTexCoord = faceVertex.TexCoord != Missing;
                bool hasNormal = faceVertex.Normal != Missing;

                if (hasTexCoord && hasNormal)
                    return new Vertex(position, Normals[faceVertex.Normal], TexCoords[faceVertex.TexCoord]);

                if (hasNormal)
                    return new Vertex(position, Normals[faceVertex.Normal]);

                if (hasTexCoord)
                    return new Vertex(position, TexCoords[faceVertex.TexCoord]);

                return new Vertex(position);
            }
        }
    }
}