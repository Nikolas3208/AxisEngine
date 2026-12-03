using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface IMaterial : IResource
    {
        public void SetShader(RenderPass renderPass, IShader shader);

        public IShader GetShader(RenderPass renderPass);

        public void SetTexture(string name, ITexture2D texture);

        void Use(RenderPass renderPass);
    }
}
