namespace AxisEngine.Core.Assets.Abstractions
{
    public interface IAssetManager : IDisposable
    {
        void SetLoadingQueue(IAssetLoadingQueue assetLoadingQueue);

        AssetStatus TryGet(Guid id, out IAsset? asset);

        AssetStatus TryGet<T>(Guid id, out T? asset) where T :  IAsset;

        T? GetAsset<T>(Guid id) where T :  IAsset;

        AssetStatus GetAssetStatus(Guid id);

        void RegisterAsset(IAsset asset);

        bool HasAsset(Guid id);

        public void LoadAllMetaData();

        public MetaData GetMetaData(Guid id);
    }
}
