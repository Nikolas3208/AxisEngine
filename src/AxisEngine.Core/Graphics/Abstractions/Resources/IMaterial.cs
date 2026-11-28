using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface IMaterial : IResource
    {
        public void SetShader(RenderPass renderPass, IShader shader);

        void Use(RenderPass renderPass);
    }
}
