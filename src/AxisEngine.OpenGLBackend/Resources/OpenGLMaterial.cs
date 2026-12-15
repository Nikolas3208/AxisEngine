using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Enums;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLMaterial : IMaterial
    {
        private Dictionary<RenderPass, IShader> _shaders;
        private Dictionary<string, ITexture2D> _textures;

        public Guid Id { get; set; }

        public OpenGLMaterial()
        {
            _shaders = new Dictionary<RenderPass, IShader>();
            _textures = new Dictionary<string, ITexture2D>();

            Id = Guid.NewGuid();
        }

        public OpenGLMaterial(Guid id)
        {
            _shaders = new Dictionary<RenderPass, IShader>();
            _textures = new Dictionary<string, ITexture2D>();
            
            Id = id;
        }

        public void SetShader(RenderPass renderPass, IShader shader)
        {
            _shaders[renderPass] = shader;
        }

        public IShader GetShader(RenderPass renderPass)
        {
            if (_shaders.TryGetValue(renderPass, out var shader))
                return shader;

            throw new Exception($"Shader on Material {Id} for RenderPass : {renderPass}, is not found.");
        }

        public void SetTexture(string name, ITexture2D texture2D)
        {
            _textures[name] = texture2D;
        }

        public void Use(RenderPass renderPass)
        {
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.CullFace);
            GL.CullFace(TriangleFace.Back);
            GL.FrontFace(FrontFaceDirection.Ccw);

            if (_shaders.TryGetValue(renderPass, out var shader))
            {
                shader.Use();

                int unit = 0;
                foreach (var texture in _textures)
                {
                    shader.SetInt($"u_Material.{texture.Key}", unit);
                    texture.Value.Use(unit);

                    unit++;
                }

                shader.SetInt($"u_ShadowMap", 10);
            }
        }
        public void Dispose()
        {
            _shaders.Clear();
        }
    }
}
