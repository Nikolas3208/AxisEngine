using AxisEngine;
using AxisEngine.Assets.Importers;
using AxisEngine.Core.Application;
using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.ECS.Systems;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace SundBox
{
    public class SundBoxAppliction : Application
    {
        private IEntityStore _entityStore;
        private List<ISystem> _systems;

        public SundBoxAppliction(ApplicationOptions options) : base(options)
        {
            window.OnLoad += Window_OnLoad;
            window.OnUpdate += Window_OnUpdate;
            window.OnRender += Window_OnRender;
            window.OnResize += Window_OnResize;
            window.OnClose += Window_OnClose;

            _entityStore = new EntityStore();
            _systems = new List<ISystem>();
        }

        private Guid _materialId = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6");

        private void Window_OnLoad()
        {
            assetLoadingQueue.RegisterAssetImporter(new ShaderImporter());
            assetLoadingQueue.RegisterAssetImporter(new Texture2DImporter());
            assetLoadingQueue.RegisterAssetImporter(new MaterialImporter());

            assetManager.LoadAllMetaData();

            _systems.Add(new MeshRenderSystem(renderer));

            _entityStore.Create(out Entity entity);
            _entityStore.AddComponent(entity, new Transform());
            _entityStore.AddComponent(entity, new MeshRender()
            {
                Mesh = Guid.NewGuid(),
                Material = _materialId
            });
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

            _systems.ForEach(s => s.Update(_entityStore));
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
