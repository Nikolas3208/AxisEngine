using AxisEngine.Core.Assets.Abstractions;

namespace AxisEngine.Core.Assets
{
    public struct NoneAssetData : IAssetData
    {
        public Guid[] Dependences => Array.Empty<Guid>();
    }
}
