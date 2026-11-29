using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface ITexture2D : IResource
    {
        int Handle { get; }
        void Use(int unit);
    }
}
