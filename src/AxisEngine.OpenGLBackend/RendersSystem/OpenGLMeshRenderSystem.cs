using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Abstractions.Resources;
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
                if (drawCmd is not MeshRenderCommand meshCmd)
                    continue;

                if(!resourceManager.TryGet<OpenGLMesh>(meshCmd.MeshId, out var mesh))
                {
                    continue;
                }
                if(!resourceManager.TryGet<OpenGLMaterial>(meshCmd.MaterailId, out var material))
                {
                    continue;
                }

                GL.Enable(EnableCap.DepthTest);

                IShader shader = material.GetShader(RenderPass.Forward);

                shader.SetMatrix4("u_Model", meshCmd.Model);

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
