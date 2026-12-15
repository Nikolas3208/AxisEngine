using AxisEngine.Core.Application;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;
using AxisEngine.Core.Resources.Placeholders;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend.RendersSystem;
using AxisEngine.OpenGLBackend.Resources;
using AxisEngine.OpenGLBackend.Resources.Creators;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLBackendFactory : IGraphicsBackendFactory
    {
        private void SetAllRenderSystem(IRenderer renderer)
        {
            renderer.RegisterRenderSystem(new OpenGLMeshRenderSystem());
            renderer.RegisterRenderSystem(new OpenGLDirectionLightSystem());
            renderer.RegisterRenderSystem(new OpenGLPointLightSystem());
            renderer.RegisterRenderSystem(new OpenGLSpotLightSystem());
            renderer.RegisterRenderSystem(new OpenGLCameraSystem());
            renderer.RegisterRenderSystem(new OpenGLShadowMapSystem());
        }

        #region Placeholder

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

        private static OpenGLTexture2D CreateTexture2DPlaceholder()
        {
            var bytes = PlaceholderImages.Loading();

            return OpenGLTexture2D.Create(Guid.NewGuid(), bytes, 64, 64, true, false);
        }

        private static OpenGLTexture2D CreateTexture2DErrorPlaceholder()
        {
            var bytes = PlaceholderImages.Error();

            return OpenGLTexture2D.Create(Guid.NewGuid(), bytes, 64, 64, true, false);
        }

        private static int CompileStage(ShaderType type, string source)
        {
            int shader = GL.CreateShader(type);
            GL.ShaderSource(shader, source);
            GL.CompileShader(shader);

            GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
            if (ok == 0)
                throw new InvalidOperationException($"Placeholder {type} compile error: {GL.GetShaderInfoLog(shader)}");

            return shader;
        }

        private static OpenGLShader CreateShaderPlaceholder()
        {
            int vs = CompileStage(ShaderType.VertexShader, PlaceholderShaderSources.Vertex);
            int fs = CompileStage(ShaderType.FragmentShader, PlaceholderShaderSources.Fragment);

            int program = GL.CreateProgram();
            GL.AttachShader(program, vs);
            GL.AttachShader(program, fs);
            GL.LinkProgram(program);

            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int linked);
            if (linked == 0)
                throw new InvalidOperationException($"Placeholder shader link error: {GL.GetProgramInfoLog(program)}");

            GL.DetachShader(program, vs);
            GL.DetachShader(program, fs);
            GL.DeleteShader(vs);
            GL.DeleteShader(fs);

            return new OpenGLShader(Guid.NewGuid(), program); // подгони под свой класс: принять готовый handle
        }

        private static OpenGLMaterial CreateMaterialPlaceholder()
        {
            var material = new OpenGLMaterial();

            material.SetShader(RenderPass.Forward, CreateShaderPlaceholder());
            material.SetTexture("diffuse", CreateTexture2DPlaceholder());

            return material;
        }

        private static OpenGLMaterial CreateMaterialErrorPlaceholder()
        {
            var material = new OpenGLMaterial();

            material.SetShader(RenderPass.Forward, CreateShaderPlaceholder());
            material.SetTexture("diffuseMap", CreateTexture2DErrorPlaceholder());

            return material;
        }

        private void RegisterDefaultPlaceholders(IResourceManager resourceManager)
        {
            resourceManager.SetPlaceholder(PlaceholderKind.Loading, () => CreateQuadPlaceholder());
            resourceManager.SetPlaceholder(PlaceholderKind.Loading, () => CreateTexture2DPlaceholder());
            resourceManager.SetPlaceholder(PlaceholderKind.Loading, () => CreateShaderPlaceholder());
            resourceManager.SetPlaceholder(PlaceholderKind.Loading, () => CreateMaterialPlaceholder());
            resourceManager.SetPlaceholder(PlaceholderKind.Error, () => CreateTexture2DErrorPlaceholder());
            resourceManager.SetPlaceholder(PlaceholderKind.Error, () => CreateMaterialErrorPlaceholder());
        }

        private void RegisterResourceCreators(IResourceLoadingQueue resourceLoadingQueue)
        {
            resourceLoadingQueue.RegisterResourceCreator(new OpenGLMaterialCreator());
            resourceLoadingQueue.RegisterResourceCreator(new OpenGLShaderCreator());
            resourceLoadingQueue.RegisterResourceCreator(new OpenGLTexture2DCreator());
            resourceLoadingQueue.RegisterResourceCreator(new OpenGLMeshCreator());
        }

        #endregion

        public GraphicsContext Create(ApplicationOptions options, IResourceManager resourceManager)
        {
            OpenGLWindow window = new OpenGLWindow(options.WindowOptions);
            OpenGLRenderer renderer = new OpenGLRenderer(resourceManager);
            OpenGLInput input = new OpenGLInput(window.GetKeyboardState(), window.GetMouseState());

            SetAllRenderSystem(renderer);
            RegisterDefaultPlaceholders(resourceManager);
            RegisterResourceCreators(resourceManager.GetResourceLoadingQueue());

            return new GraphicsContext(window, renderer, input);
        }
    }
}
