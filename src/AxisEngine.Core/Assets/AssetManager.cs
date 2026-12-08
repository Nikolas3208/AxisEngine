using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;
using System.Text.Json;

namespace AxisEngine.Assets
{
    public class AssetManager : IAssetManager
    {
        private readonly Dictionary<Guid, IAsset> _assets;
        private readonly Dictionary<Guid, AssetStatus> _assetsStatus;
        private readonly Dictionary<Guid, MetaData> _metaDatas;

        private IAssetLoadingQueue _assetLoadingQueue;

        private readonly JsonSerializerOptions _metaDataSerializeOptions;

        private string _baseAssetFolder;

        public AssetManager(string baseAssetFolder)
        {
            _baseAssetFolder = baseAssetFolder;

            _assets = new Dictionary<Guid, IAsset>();
            _assetsStatus = new Dictionary<Guid, AssetStatus>();
            _metaDatas = new Dictionary<Guid, MetaData>();

            _metaDataSerializeOptions = new JsonSerializerOptions()
            {
                IncludeFields = true,
                WriteIndented = true,
            };
        }

        private void SaveMetaData(string path, MetaData metaData)
        {
            string json = JsonSerializer.Serialize(metaData, _metaDataSerializeOptions);

            File.WriteAllText(path, json);
        }

        public void SetLoadingQueue(IAssetLoadingQueue assetLoadingQueue)
        {
            _assetLoadingQueue = assetLoadingQueue;
        }

        public AssetStatus TryGet(Guid id, out IAsset? asset)
        {
            asset = null;

            if(_assets.TryGetValue(id, out asset))
            {
                return AssetStatus.Ready;
            }

            if (_assetsStatus.TryGetValue(id, out AssetStatus status) && status == AssetStatus.Failed)
            {
                return AssetStatus.Failed;
            }
            if (_assetsStatus.TryGetValue(id, out status) && status == AssetStatus.Loading)
            {
                return AssetStatus.Loading;
            }

            if (!_metaDatas.TryGetValue(id, out var metaData))
                return AssetStatus.Failed;


            if (metaData.AssetData.Dependences is not null && metaData.AssetData.Dependences.Length != 0)
            {
                foreach (var dependence in metaData.AssetData.Dependences)
                {
                    _assetsStatus[dependence] = AssetStatus.Loading;
                    _assetLoadingQueue.AddToQueue(GetMetaData(dependence));
                }
            }

            _assetsStatus[id] = AssetStatus.Loading;
            _assetLoadingQueue.AddToQueue(metaData);

            return AssetStatus.Loading;
        }

        public AssetStatus TryGet<T>(Guid id, out T? asset) where T : IAsset
        {
            asset = default(T);

            AssetStatus status = TryGet(id, out IAsset? iAsset);

            if (status == AssetStatus.Ready)
                asset = (T)iAsset;

            return status;
        }

        public T? GetAsset<T>(Guid id) where T : IAsset
        {
            throw new NotImplementedException();
        }

        public AssetStatus GetAssetStatus(Guid id)
        {
            if (_assetsStatus.TryGetValue(id, out var status))
                return status;

            return AssetStatus.NotLoad;
        }

        public void RegisterAsset(IAsset asset)
        {
            _assets[asset.Id] = asset;

            _assetsStatus[asset.Id] = AssetStatus.Ready;

            string? path = Path.GetDirectoryName(asset.FilePath);
            string metaPath = $"{path}\\{asset.Name}.meta";

            SaveMetaData(metaPath, new MetaData(asset.Id, asset.Name, asset.FilePath, asset.Data));
        }

        public bool HasAsset(Guid id)
        {
            return _assets.ContainsKey(id);
        }

        public void LoadAllMetaData()
        {
            var excludedExtensions = new[] { ".meta" };

            var assetsPath = Directory.GetFiles(_baseAssetFolder, "*.*", SearchOption.AllDirectories)
                .Where(file =>
                {
                    string ext = Path.GetExtension(file).ToLower();
                    if (excludedExtensions.Contains(ext)) return false;

                    return true;
                })
                .ToArray();

            foreach (var assetPath in assetsPath)
            {
                string name = Path.GetFileNameWithoutExtension(assetPath);
                string? path = Path.GetDirectoryName(assetPath);

                if (string.IsNullOrEmpty(path))
                    throw new Exception("Relative path to meta directory is null or empty.");

                string metaPath = $"{path}/{name}.meta";
                
                if (File.Exists(metaPath))
                {
                    string fullPath = Path.GetFullPath(metaPath);
                    var jsonMeta = File.ReadAllText(metaPath);

                    var metaData = JsonSerializer.Deserialize<MetaData>(jsonMeta, _metaDataSerializeOptions);

                    if(metaData.Id.Equals(Guid.Parse("2822e15a-719b-433a-a140-055c45e2ee90")))
                    {

                    }
                    _metaDatas.TryAdd(metaData.Id, metaData);
                }
                else
                {
                    var metaData = new MetaData(name, assetPath);

                    _metaDatas.Add(metaData.Id, metaData);

                    SaveMetaData(metaPath, metaData);
                }
            }
        }

        public MetaData GetMetaData(Guid id)
        {
            return _metaDatas.TryGetValue(id, out var metaData) ? metaData : throw new KeyNotFoundException($"MetaData with id {id} not found.");
        }

        public void Dispose()
        {
            foreach(var asset in _assets)
            {
                asset.Value.Dispose();
            }

            _assets.Clear();
            _assetsStatus.Clear();
            _metaDatas.Clear();
        }
    }
}
