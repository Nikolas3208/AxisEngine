using AxisEngine.Core.Assets;

namespace AxisEngine.Core.Graphics.Assets
{
    public class MaterialAsset : Asset
    {
        public MaterialAssetData MaterialData { get => (MaterialAssetData)Data; private set => Data = value; }

        public MaterialAsset() : base()
        {
        }

        public MaterialAsset(string name, string filePath, MaterialAssetData data) : base(name, filePath, data)
        {
        }

        public MaterialAsset(Guid id, string name, string filePath, MaterialAssetData data) : base(id, name, filePath, data)
        {
        }
    }
}
