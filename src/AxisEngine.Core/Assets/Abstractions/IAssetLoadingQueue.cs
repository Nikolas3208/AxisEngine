namespace AxisEngine.Core.Assets.Abstractions
{
    public interface IAssetLoadingQueue
    {
        void AddToQueue(MetaData metaData);

        void RegisterAssetImporter(IAssetImporter assetImporter);

        IAssetImporter GetAssetImporter(string extension);

        void LoadAll();
    }
}
