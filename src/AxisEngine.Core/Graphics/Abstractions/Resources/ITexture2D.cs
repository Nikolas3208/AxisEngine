using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface ITexture2D : IResource
    {
        void Use(uint unit);
    }
}
