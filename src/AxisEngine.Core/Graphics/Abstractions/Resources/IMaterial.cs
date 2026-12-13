using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.Core.Graphics.Abstractions.Resources
{
    public interface IMaterial : IResource
    {
        public void SetShader(RenderPass renderPass, IShader shader);

        IReadOnlyDictionary<string, UniformValue> Uniforms { get; }
        void SetUniform(string name, UniformValue value);
        bool RemoveUniform(string name);
        void Use(RenderPass renderPass);
    }
}
