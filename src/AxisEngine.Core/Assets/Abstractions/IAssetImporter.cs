namespace AxisEngine.Core.Assets.Abstractions
{
    public interface IAssetImporter
    {
        string[] SupportedAssets { get; }

        Task<IAsset> Import(MetaData metaData);
    }
}
