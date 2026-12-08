using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Assets
{
    public class AssetLoadingQueue : IAssetLoadingQueue
    {
        private readonly Queue<MetaData> _loadingQueue;
        private readonly Dictionary<string, IAssetImporter> _assetImporters;
        private readonly IAssetManager _assetManager;

        private int _countLoadingTheFrame = 0;

        public const int MaxLoadingTheFrame = 4;

        public AssetLoadingQueue(IAssetManager assetManager)
        {
            _assetManager = assetManager;

            _loadingQueue = new Queue<MetaData>();
            _assetImporters = new Dictionary<string, IAssetImporter>();
        }

        private async Task<IAsset> LoadAsset(MetaData metaData)
        {
            var assetImporter = GetAssetImporter(metaData.Extension);

            return await Task.Run(async () =>
                await assetImporter.Import(metaData));
        }

        public void AddToQueue(MetaData metaData)
        {
            _loadingQueue.Enqueue(metaData);
        }

        public void LoadAll()
        {
            _countLoadingTheFrame = 0;

            while (_loadingQueue.Count > 0 && _countLoadingTheFrame <= MaxLoadingTheFrame)
            {
                var data = _loadingQueue.Dequeue();

                var asset = LoadAsset(data).Result;

                Console.WriteLine($"Load Asset {asset.Name} with id {asset.Id}");

                _assetManager.RegisterAsset(asset);

                _countLoadingTheFrame++;
            }
        }

        public void RegisterAssetImporter(IAssetImporter assetImporter)
        {
            foreach(var extension in assetImporter.SupportedAssets)
                _assetImporters[extension] = assetImporter;
        }

        public IAssetImporter GetAssetImporter(string extension)
        {
            return _assetImporters.TryGetValue(extension, out var assetImporter) ? assetImporter : throw new KeyNotFoundException($"AssetImporter with supported extension: {extension} not found.");
        }
    }
}