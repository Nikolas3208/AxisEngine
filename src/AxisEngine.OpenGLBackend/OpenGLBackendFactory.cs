using AxisEngine.Core.Application;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Resources;
using AxisEngine.Core.Resources.Placeholders;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend.RendersSystem;
using AxisEngine.OpenGLBackend.Resources;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLBackendFactory : IGraphicsBackendFactory
    {
        public static void RegisterRenderSystems(IRenderer renderer)
        {
            var lights = new OpenGLLightRenderSystem();
            renderer.RegisterRenderSystem(lights);
            renderer.RegisterRenderSystem(new OpenGLMeshRenderSystem(lights));
        }

        public static OpenGLMesh CreateQuad()
            => CreateMesh(PlaceholderGeometry.QuadVertices(), PlaceholderGeometry.QuadIndices());

        public static OpenGLMesh CreateMesh(Vertex[] vertices, uint[] indices)
        {
            var mesh = new OpenGLMesh { OwnsBuffers = true };
            mesh.Bind();
            var vbo = new OpenGLVertexBuffer(vertices);
            var ibo = new OpenGLIndexBuffer(indices);

            var layout = new VertexBufferLayout(
                new VertexBufferElement(0, 3, Vertex.SizeInByte, 0),
                new VertexBufferElement(1, 3, Vertex.SizeInByte, Vector3.SizeInByte),
                new VertexBufferElement(2, 2, Vertex.SizeInByte, Vector3.SizeInByte * 2));

            mesh.SetIndexBuffer(ibo);
            mesh.AddVertexBuffer(vbo, layout);
            mesh.IsComplate = true;

            mesh.Unbind();
            return mesh;
        }

        private void RegisterDefaultPlaceholders(IResourceManager resourceManager)
        {
            resourceManager.SetPlaceholder(() =>
            {
                var mesh = CreateQuad();
                mesh.Id = Guid.Empty;
                return mesh;
            });
        }

        public GraphicsContext Create(ApplicationOptions options, IResourceManager resourceManager)
        {
            IWindow window = new OpenGLWindow(options.WindowOptions);
            IRenderer renderer = new OpenGLRenderer(resourceManager);

            RegisterRenderSystems(renderer);
            RegisterDefaultPlaceholders(resourceManager);

            return new GraphicsContext(window, renderer);
        }
    }
}
