using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;
using AxisEngine.OpenGLBackend.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.RendersSystem;

public class OpenGLMeshRenderSystem : IRenderSystem
{
    private readonly OpenGLLightRenderSystem _lights;
    private readonly LightingFramebuffer _target = new();

    public OpenGLMeshRenderSystem() : this(new OpenGLLightRenderSystem()) { }
    public OpenGLMeshRenderSystem(OpenGLLightRenderSystem lights) => _lights = lights;
    public Type SupportedDrawCommand => typeof(MeshRenderCommand);
    public int Priority => 5000;

    public void Render(IReadOnlyList<IDrawCommand> drawCommands, IResourceManager resources)
    {
        if (drawCommands.Count == 0) return;
        // Keep depth testing for ambient-only frames after the last light is removed.
        if (_lights.Count > 0 || HasLitMaterial()) _target.Render(DrawMeshes);
        else DrawMeshes();

        bool HasLitMaterial()
        {
            foreach (var draw in drawCommands)
                if (draw is MeshRenderCommand command &&
                    resources.Get(command.MaterailId) is OpenGLMaterial { UsesLighting: true })
                    return true;
            return false;
        }

        void DrawMeshes()
        {
            foreach (var draw in drawCommands)
            {
                if (draw is not MeshRenderCommand command ||
                    !resources.TryGet<OpenGLMesh>(command.MeshId, out var mesh) || mesh == null ||
                    !resources.TryGet<OpenGLMaterial>(command.MaterailId, out var material) || material == null ||
                    !material.TryUse(RenderPass.Forward, out var shader) || shader == null)
                    continue;

                if (shader is OpenGLShader gl && shader.HasUniform("uLightCount"))
                {
                    gl.SetMatrix4("uModel", command.Model);
                    gl.SetMatrix4("uViewProjection", command.ViewProjection);
                    _lights.Apply(shader);
                }
                mesh.Bind();
                GL.DrawElements(PrimitiveType.Triangles, mesh.IndicesCount, DrawElementsType.UnsignedInt, 0);
            }
        }
    }

    public void Dispose() => _target.Dispose();
}
