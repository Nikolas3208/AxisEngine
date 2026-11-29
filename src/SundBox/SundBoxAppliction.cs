using AxisEngine;
using AxisEngine.Assets.Importers;
using AxisEngine.Core.Application;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Events;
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
        private Guid _materialId = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6");
        private Guid _shaderId = Guid.Parse("35a0dc9b-2dcc-46ef-96e6-02e9a7060bbb");

        private void Window_OnLoad()
        {
            assetLoadingQueue.RegisterAssetImporter(new ShaderImporter());
            assetLoadingQueue.RegisterAssetImporter(new MaterialImporter());

            assetManager.LoadAllMetaData();

            resourceLoadingQueue.RegisterResourceCreator(new OpenGLMaterialCreator());
            resourceLoadingQueue.RegisterResourceCreator(new OpenGLShaderCreator());
        }

        private void Window_OnUpdate()
        {
            assetLoadingQueue.LoadAll();
            resourceLoadingQueue.LoadAll();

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
