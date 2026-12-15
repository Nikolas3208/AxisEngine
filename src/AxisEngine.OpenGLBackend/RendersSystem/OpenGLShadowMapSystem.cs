using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.RendersSystem
{
    public class OpenGLShadowMapSystem : IRenderSystem
    {
        private Guid _shaderShadow = Guid.Parse("7e7e3808-f232-462b-9fe7-f2540c9b8e6c");

        public Type SupportedDrawCommand => typeof(MeshRenderCommand);

        public RenderPass SupportedPass => RenderPass.Shadow;

        public int Priority => 1500;

        public static Matrix4 LightSpaceMatrix;

        public OpenGLShadowMapSystem()
        {

        }

        private static Matrix4 SpaceMatrix(Vector3 direction)
        {
            var center = new Vector3(0, 0, 0);   // примерно центр Sponza, подберите
            var radius = 1000f;

            var dir = Vector3.Normalize(direction);
            var eye = center - dir* 10 ;
            var view = Matrix4.LookAt(eye, center, Vector3.UnitY);
            var projection = Matrix4.CreateOrthographic(8192, 8192, 1f, 10000);

            return view * projection;
        }

        public void Render(IRenderer renderer, IResourceManager resourceManager)
        {
            var meshRenderCommand = renderer.GetDrawCommands<MeshRenderCommand>();
            var directionLightCommand = renderer.GetDrawCommands<DirectionLightCommand>();

            GL.CullFace(TriangleFace.Front);

            foreach (var lightCmd in directionLightCommand)
            {
                var lightSpace = SpaceMatrix(lightCmd.Direction);

                foreach (var drawCmd in meshRenderCommand)
                {
                    if (!resourceManager.TryGet<OpenGLMesh>(drawCmd.MeshId, out var mesh))
                        continue;

                    if (mesh is null)
                        throw new Exception($"Mesh with id {drawCmd.MeshId} is null.");

                    foreach (var subMesh in mesh.SubMeshes)
                    {
                        if (!resourceManager.TryGet<OpenGLShader>(_shaderShadow, out var shader))
                            continue;

                        LightSpaceMatrix = lightSpace;

                        shader.Use();
                        shader.SetMatrix4("u_Model", drawCmd.Model);
                        shader.SetMatrix4("u_LightSpaceMatrix", lightSpace);
                        mesh.Bind();

                        GL.DrawElements(PrimitiveType.Triangles, subMesh.IndexCount, DrawElementsType.UnsignedInt, (IntPtr)(subMesh.IndexStart * sizeof(uint)));

                        mesh.Unbind();
                    }
                }
            }

            GL.CullFace(TriangleFace.Back);

        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
