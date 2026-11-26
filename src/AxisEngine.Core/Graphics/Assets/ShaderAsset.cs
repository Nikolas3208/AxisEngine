using AxisEngine.Core.Assets;

namespace AxisEngine.Core.Graphics.Assets
{
    public class ShaderAsset : Asset
    {
        public ShaderAssetData ShaderData { get => (ShaderAssetData)Data; private set => Data = value; }

        public ShaderAsset() : base()
        {
        }

        public ShaderAsset(string name, string filePath, ShaderAssetData data) : base(name, filePath, data)
        {
        }

        public ShaderAsset(Guid id, string name, string filePath, ShaderAssetData data) : base(id, name, filePath, data)
        {
        }
    }
}
