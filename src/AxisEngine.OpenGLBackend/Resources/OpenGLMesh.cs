using AxisEngine.Core.Graphics.Abstractions.Resources;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLMesh : IGpuMesh
    {
        public Guid Id { get; set; }
        public bool IsComplate { get; set; }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
