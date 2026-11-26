using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Resources;
using AxisEngine.OpenGLBackend.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.RendersSystem
{
    public class OpenGLMeshRenderSystem : IRenderSystem
    {
        public Type SupportedDrawCommand => typeof(MeshRenderCommand);

        public int Priority => 5000;

        public void Render(IReadOnlyList<IDrawCommand> drawCommands, IResourceManager resourceManager)
        {
            foreach(var drawCmd in drawCommands)
            {
                if (drawCmd is not MeshRenderCommand command)
                    continue;

                if(!resourceManager.TryGet<OpenGLMesh>(command.MeshId, out var mesh))
                {

                }
                if(!resourceManager.TryGet<OpenGLMaterial>(command.MaterailId, out var material))
                {

                }

                GL.DrawElements(PrimitiveType.Triangles, 0, DrawElementsType.UnsignedInt, mesh.IndexCount);
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
