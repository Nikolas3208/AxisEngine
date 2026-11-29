using AxisEngine.Core.Application;
using AxisEngine.Core.Assets.Abstractions;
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
        private void SetAllRenderSystem(IRenderer renderer)
        {
            renderer.RegisterRenderSystem(new OpenGLMeshRenderSystem());
        }

        private static OpenGLMesh CreateQuadPlaceholder()
        {
            var mesh = new OpenGLMesh { Id = Guid.Empty };

            Vertex[] vertices = PlaceholderGeometry.QuadVertices();
            uint[] indices = PlaceholderGeometry.QuadIndices();

            var vbo = new OpenGLVertexBuffer(vertices);   // подгони конструктор
            var ibo = new OpenGLIndexBuffer(indices);     // подгони конструктор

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
            resourceManager.SetPlaceholder(() => CreateQuadPlaceholder());
        }

        public GraphicsContext Create(ApplicationOptions options, IResourceManager resourceManager)
        {
            IWindow window = new OpenGLWindow(options.WindowOptions);
            IRenderer renderer = new OpenGLRenderer(resourceManager);

            SetAllRenderSystem(renderer);
            RegisterDefaultPlaceholders(resourceManager); // раньше метод нигде не вызывался

            return new GraphicsContext(window, renderer);
        }
    }
}
