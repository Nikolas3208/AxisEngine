using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface IMaterial : IResource
    {
        void Use(RenderPass renderPass);
    }
}
