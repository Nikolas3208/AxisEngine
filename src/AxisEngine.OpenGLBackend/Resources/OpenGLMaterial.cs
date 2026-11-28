using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Enums;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLMaterial : IMaterial
    {
        private Dictionary<RenderPass, IShader> _shaders;

        public Guid Id { get; set; }

        public OpenGLMaterial()
        {
            _shaders = new Dictionary<RenderPass, IShader>();

            Id = Guid.NewGuid();
        }

        public OpenGLMaterial(Guid id)
        {
            _shaders = new Dictionary<RenderPass, IShader>();

            Id = id;
        }

        public void SetShader(RenderPass renderPass, IShader shader)
        {
            _shaders[renderPass] = shader;
        }

        public void Use(RenderPass renderPass)
        {
            if(_shaders.TryGetValue(renderPass, out var shader))
            {
                shader.Use();
            }
        }
        public void Dispose()
        {
            _shaders.Clear();
        }
    }
}
