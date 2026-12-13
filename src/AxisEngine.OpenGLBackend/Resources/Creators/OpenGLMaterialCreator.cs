using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Resources;

namespace AxisEngine.OpenGLBackend.Resources.Creators
{
    public class OpenGLMaterialCreator : IResourceCreator
    {
        public Type SupportedType => typeof(MaterialAsset);

        public IResource Create(IAsset asset, IResourceManager resourceManager)
        {
            if (asset is not MaterialAsset materialAsset)
                throw new Exception($"Filed to create Material. Asset is not {nameof(MaterialAsset)}");

            var material = new OpenGLMaterial(asset.Id);

            foreach (var shaderDto in materialAsset.MaterialData.Shaders ?? [])
            {
                var renderPass = shaderDto.Key;
                var shaderId = shaderDto.Value;

                if (resourceManager.TryGet(shaderId, out OpenGLShader? shader) && shader != null)
                    material.SetShader(renderPass, shader);
            }

            if (materialAsset.MaterialData.Uniforms is { } uniforms)
                foreach (var (name, value) in uniforms)
                    material.SetUniform(name, value);

            return material;
        }
    }
}
