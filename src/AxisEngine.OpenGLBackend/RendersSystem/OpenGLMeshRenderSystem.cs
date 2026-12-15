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

        public RenderPass SupportedPass => RenderPass.Forward;

        public int Priority => 5000;

        public void Render(IRenderer renderer, IResourceManager resourceManager)
        {
            var drawCommands = renderer.GetDrawCommands<MeshRenderCommand>();

            foreach (var drawCmd in drawCommands)
            {
                if (!resourceManager.TryGet<OpenGLMesh>(drawCmd.MeshId, out var mesh))
                    continue;

                if (mesh is null)
                    throw new Exception($"Mesh with id {drawCmd.MeshId} is null.");

                foreach (var subMesh in mesh.SubMeshes)
                {
                    if (!drawCmd.Materials.TryGetValue(subMesh.MaterialName, out var materialId))
                    {
                        materialId = Guid.Empty;
                    }

                    if (resourceManager.TryGet<OpenGLMaterial>(materialId, out var material))
                    {
                        if (material is null)
                            throw new Exception($"Material with id {materialId} is null.");

                        IShader shader = material.GetShader(RenderPass.Forward);


                        material.Use(SupportedPass);
                        shader.SetMatrix4("u_Model", drawCmd.Model);
                        shader.SetMatrix4("u_LightSpaceMatrix", OpenGLShadowMapSystem.LightSpaceMatrix);
                        mesh.Bind();    

                        GL.DrawElements(PrimitiveType.Triangles, subMesh.IndexCount, DrawElementsType.UnsignedInt, (IntPtr)(subMesh.IndexStart * sizeof(uint)));

                        mesh.Unbind();
                    }
                }
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
