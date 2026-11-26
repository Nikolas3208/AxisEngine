using AxisEngine.Core.Graphics.Abstractions.Resources;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLTexture2D : ITexture2D
    {
        public Guid Id { get; set; }

        public void Use(uint unit)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
