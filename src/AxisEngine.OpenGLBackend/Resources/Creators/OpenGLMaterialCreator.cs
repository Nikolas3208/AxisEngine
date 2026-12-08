using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Resources;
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

            IMaterial material = new OpenGLMaterial(asset.Id);


            if (materialAsset.MaterialData.Shaders is not null)
                foreach (var shaderDto in materialAsset.MaterialData.Shaders)
                {
                    var renderPass = shaderDto.Key;
                    var shaderId = shaderDto.Value;

                    if (resourceManager.TryGet(shaderId, out OpenGLShader? shader))
                        material.SetShader(renderPass, shader);
                }

            if (materialAsset.MaterialData.Textures is not null)
                foreach (var textureDto in materialAsset.MaterialData.Textures)
                {
                    var renderPass = textureDto.Key;
                    var shaderId = textureDto.Value;

                    if (resourceManager.TryGet(shaderId, out OpenGLTexture2D? texture))
                        material.SetTexture(renderPass, texture);
                }

            return material;
        }
    }
}
