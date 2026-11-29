using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Assets;
using System.Text.Json;

namespace AxisEngine.Assets.Importers
{
    public class MaterialImporter : IAssetImporter
    {
        private JsonSerializerOptions _options = new JsonSerializerOptions()
        {
            IncludeFields = true,
            WriteIndented = true
        };

        public string[] SupportedAssets => [".material"];

        public async Task<IAsset> Import(MetaData metaData)
        {
            MaterialAssetData data = default(MaterialAssetData);

            using (Stream json = File.OpenRead(metaData.FilePath))
            {
                data = await JsonSerializer.DeserializeAsync<MaterialAssetData>(json, _options);
            }

            return new MaterialAsset(metaData.Id, metaData.Name, metaData.FilePath, data);
        }
    }
}
