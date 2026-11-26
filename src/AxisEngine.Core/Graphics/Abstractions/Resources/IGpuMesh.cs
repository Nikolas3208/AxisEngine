using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface IGpuMesh : IResource
    {
        public uint IndexCount { get; }
    }
}
