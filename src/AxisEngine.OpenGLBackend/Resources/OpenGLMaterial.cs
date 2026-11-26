using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Enums;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLMaterial : IMaterial
    {
        public Guid Id { get; set; }
        public bool IsComplate { get; set; }

        public void Use(RenderPass renderPass)
        {
            throw new NotImplementedException();
        }
        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
