using AxisEngine.Core.Assets;

namespace AxisEngine.Core.Graphics.Assets
{
    public class MeshAsset : Asset
    {
        public MeshAssetData MeshData { get => (MeshAssetData)Data; private set => Data = value; }

        public MeshAsset() : base()
        {
        }

        public MeshAsset(string name, string filePath, MeshAssetData data) : base(name, filePath, data)
        {
        }

        public MeshAsset(Guid id, string name, string filePath, MeshAssetData data) : base(id, name, filePath, data)
        {
        }
    }
}
