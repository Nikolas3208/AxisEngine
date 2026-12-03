using AxisEngine;
using AxisEngine.Assets.Importers;
using AxisEngine.Core.Application;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.Mathematics;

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
            assetLoadingQueue.RegisterAssetImporter(new Texture2DImporter());
            assetLoadingQueue.RegisterAssetImporter(new MaterialImporter());

            assetManager.LoadAllMetaData();
        }

        private void Window_OnUpdate(float dt)
        {
            assetLoadingQueue.LoadAll();
            resourceLoadingQueue.LoadAll();

            var eye = new Vector3(0f, 0f, 3f);   // камера на расстоянии 3 по оси Z
            var target = Vector3.Zero;              // смотрим в (0, 0, 0)

            var projection = Matrix4.CreatePerspectiveFieldOfView(
                1.57f,   // FOV 90° ≈1.5708
                800f / 600f,          // aspect
                0.1f,                 // near
                100f);                // far

            var view = Matrix4.LookAt(eye, target, Vector3.UnitY);

            renderer.Add(new CameraCommand(projection, view, eye));

            renderer.Add(new MeshRenderCommand(_meshId, _materialId, Matrix4.Identity));
        }

        private void Window_OnRender()
        {
            window.ClearBuffers(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            renderer.Render();

            window.SwapBuffers();
        }

        private void Window_OnResize(EventArgsResize e)
        {
            renderer.Resize(e.Width, e.Height);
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
