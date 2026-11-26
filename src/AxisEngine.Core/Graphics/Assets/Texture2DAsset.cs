using AxisEngine.Core.Assets;

namespace AxisEngine.Core.Graphics.Assets
{
    public class Texture2DAsset : Asset
    {
        public Texture2DAssetData TextureData { get => (Texture2DAssetData)Data; private set => Data = value; }

        public Texture2DAsset() : base()
        {
        }

        public Texture2DAsset(string name, string filePath, Texture2DAssetData data) : base(name, filePath, data)
        {
        }

        public Texture2DAsset(Guid id, string name, string filePath, Texture2DAssetData data) : base(id, name, filePath, data)
        {
        }
    }
}
