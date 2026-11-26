using AxisEngine;
using AxisEngine.Assets;
using AxisEngine.Core.Application;
using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Resources;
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

        private Mesh3d _mesh;
        private IGpuMesh _gpuMesh;

        private Guid _meshId;
        private Guid _materialId;

        private void Window_OnLoad()
        {
            assetManager = new AssetManager("Assets");
            assetLoadingQueue = new AssetLoadingQueue(assetManager);

            assetManager.SetLoadingQueue(assetLoadingQueue);
            assetManager.LoadAllMetaData();

            _mesh = new Mesh3d();

            _mesh.AddVertex(new Vertex(new Vector3(0.0f, 0.5f, 0.0f)));
            _mesh.AddVertex(new Vertex(new Vector3(0.5f, 0.0f, 0.0f)));
            _mesh.AddVertex(new Vertex(new Vector3(-0.5f, 0.0f, 0.0f)));
        }

        private void Window_OnUpdate()
        {
            renderer.Add(new MeshRenderCommand()
            {
                MeshId = _meshId,
                MaterailId = _materialId
            });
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
