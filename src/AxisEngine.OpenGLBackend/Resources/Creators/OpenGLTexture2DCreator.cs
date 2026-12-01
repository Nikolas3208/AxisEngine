using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Resources;

namespace AxisEngine.OpenGLBackend.Resources.Creators;

public class OpenGLTexture2DCreator : IResourceCreator
{
    public Type SupportedType => typeof(Texture2DAsset);
    public IResource Create(IAsset asset, IResourceManager resourceManager)
    {
        if (asset is not Texture2DAsset texture2DAsset)
            throw new Exception($"Filed to create Texture2D. Asset {asset.Id} is not Texture2DAsset.");

        var data = texture2DAsset.TextureData;

        return OpenGLTexture2D.Create(asset.Id, data.Data, data.Width, data.Height,
            data.Repeat, data.Smooth);
    }
}