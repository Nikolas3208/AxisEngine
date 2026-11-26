using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Assets
{
    public abstract class Asset : IAsset
    {
        public Guid Id { get; protected set; }

        public string Name { get; protected set; }

        public string FilePath { get; protected set; }

        public IAssetData Data { get; protected set; }

        public Asset()
        {
            Id = Guid.Empty;
            Name = string.Empty;
            FilePath = string.Empty;
            Data = default(NoneAssetData);
        }

        public Asset(string name, string filePath)
        {
            Id = Guid.NewGuid();
            Name = name;
            FilePath = filePath;
            Data = default(NoneAssetData);
        }

        public Asset(string name, string filePath, IAssetData assetData)
        {
            Id = Guid.NewGuid();
            Name = name;
            FilePath = filePath;
            Data = assetData;
        }

        public Asset(Guid id, string name, string filePath)
        {
            Id = id;
            Name = name;
            FilePath = filePath;
            Data = default(NoneAssetData);
        }

        public Asset(Guid id, string name, string filePath, IAssetData assetData)
        {
            Id = id;
            Name = name;
            FilePath = filePath;
            Data = assetData;
        }

        public virtual void Dispose()
        {
            Name = string.Empty;
            FilePath = string.Empty;
            Data = default(NoneAssetData);
        }
    }
}
