using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Enums;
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
                    throw new Exception($"Mesh with id {command.MeshId} not found.");
                }
                if(!resourceManager.TryGet<OpenGLMaterial>(command.MaterailId, out var material))
                {
                    throw new Exception($"Material with id {command.MaterailId} not found.");
                }

                material.Use(RenderPass.Forward);
                mesh.Bind();

                GL.DrawElements(PrimitiveType.Triangles, mesh.IndicesCount, DrawElementsType.UnsignedInt, 0);
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
