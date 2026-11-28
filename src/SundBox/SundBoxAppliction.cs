using AxisEngine;
using AxisEngine.Assets;
using AxisEngine.Core.Application;
using AxisEngine.Core.Assets;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.Core.Resources;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend;
using AxisEngine.OpenGLBackend.Resources;
using AxisEngine.OpenGLBackend.Resources.Creators;

namespace SundBox
{
    public class SundBoxAppliction : Application
    {
        public SundBoxAppliction(ApplicationOptions options) : base(options)
        {
            window.OnLoad += Window_OnLoad;
            window.OnUpdate += Window_OnUpdate;
            window.OnRender += Window_OnRender;
            window.OnResize += Window_OnResize;
            window.OnClose += Window_OnClose;
        }

        private Guid _meshId = Guid.NewGuid();
        private Guid _materialId = Guid.NewGuid();
        private Guid _shaderId = Guid.NewGuid();

        private void Window_OnLoad()
        {
            assetManager = new AssetManager("Assets");
            assetLoadingQueue = new AssetLoadingQueue(assetManager);

            assetManager.SetLoadingQueue(assetLoadingQueue);
            assetManager.LoadAllMetaData();

            IResourceCreator shaderCreator = new OpenGLShaderCreator();

            Mesh3d mesh = new Mesh3d();

            mesh.AddVertex(new Vertex(new Vector3(0.5f, 0.5f, 0.0f)));
            mesh.AddVertex(new Vertex(new Vector3(0.5f, -0.5f, 0.0f)));
            mesh.AddVertex(new Vertex(new Vector3(-0.5f, -0.5f, 0.0f)));
            mesh.AddVertex(new Vertex(new Vector3(-0.5f, 0.5f, 0.0f)));

            mesh.AddIndex(0);
            mesh.AddIndex(1);
            mesh.AddIndex(3);
            mesh.AddIndex(1);
            mesh.AddIndex(2);
            mesh.AddIndex(3);

            IGpuMesh gpuMesh = new OpenGLMesh(_meshId);

            IVertexBuffer vertexBuffer = new OpenGLVertexBuffer(mesh.Vertices);
            IIndexBuffer indexBuffer = new OpenGLIndexBuffer(mesh.Indices);

            gpuMesh.SetIndexBuffer(indexBuffer);
            gpuMesh.AddVertexBuffer(vertexBuffer, new VertexBufferLayout(new VertexBufferElement(0, 3, Vertex.SizeInByte, 0)));

            ShaderAssetData shaderData = new ShaderAssetData(
                "#version 330 core\r\n" +
                "layout (location = 0) in vec3 aPosition;\r\n\r\n" +
                "void main()\r\n" +
                "{\r\n" +
                "    gl_Position = vec4(aPosition, 1.0);\r\n" +
                "}",
                "#version 330 core\r\n" +
                "out vec4 FragColor;\r\n\r\n" +
                "void main()\r\n" +
                "{\r\n" +
                "    FragColor = vec4(1.0f, 0.5f, 0.2f, 1.0f);\r\n" +
                "}");

            IAsset shaderAsset = new ShaderAsset(_shaderId, "default", "", shaderData);

            IShader shader = (OpenGLShader)shaderCreator.Create(shaderAsset);
            resourceManager.RegisterResource(_shaderId, shader);

            IMaterial material = new OpenGLMaterial(_materialId);
            material.SetShader(RenderPass.Forward, shader);

            resourceManager.RegisterResource(_meshId, gpuMesh);
            resourceManager.RegisterResource(_materialId, material);
        }

        private void Window_OnUpdate()
        {
            renderer.Add(new MeshRenderCommand(_meshId, _materialId));
        }

        private void Window_OnRender()
        {
            window.ClearBuffers(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            renderer.Render();

            window.SwapBuffers();
        }

        private void Window_OnResize(EventArgsResize obj)
        {

        }

        private void Window_OnClose()
        {
            Dispose();
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
