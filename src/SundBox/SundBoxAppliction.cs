using AxisEngine;
using AxisEngine.Assets.Importers;
using AxisEngine.Core.Application;
using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.ECS.Systems;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace SundBox
{
    public class SundBoxAppliction : Application
    {
        private IEntityStore _entityStore;
        private List<IUpdateSystem> _updateSystems;
        private List<IResizeSystem> _resizeSystems;

        public SundBoxAppliction(ApplicationOptions options) : base(options)
        {
            window.OnLoad += Window_OnLoad;
            window.OnUpdate += Window_OnUpdate;
            window.OnRender += Window_OnRender;
            window.OnResize += Window_OnResize;
            window.OnClose += Window_OnClose;

            _entityStore = new EntityStore();
            _updateSystems = new List<IUpdateSystem>();
            _resizeSystems = new List<IResizeSystem>();
        }

        private Guid meshEntityId = Guid.NewGuid();
        private Guid _materialId = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6");
        private Guid _meshId = Guid.Parse("86023235-329a-42b8-a1e4-2d81eb9a7762");
        private Guid _meshTestId = Guid.Parse("3c219e11-1535-4de6-bdc9-c6bb15696067");

        private void Window_OnLoad()
        {
            assetLoadingQueue.RegisterAssetImporter(new ShaderImporter());
            assetLoadingQueue.RegisterAssetImporter(new Texture2DImporter());
            assetLoadingQueue.RegisterAssetImporter(new MaterialImporter());
            assetLoadingQueue.RegisterAssetImporter(new ObjImporter());

            assetManager.LoadAllMetaData();

            _updateSystems.Add(new CameraSystem(renderer));
            _updateSystems.Add(new MeshRenderSystem(renderer));

            _resizeSystems.Add(new CameraResizeSystem());

            _entityStore.Create(out Entity cameraEntity);
            _entityStore.AddComponent(cameraEntity, new Transform()
            {
                Position = new Vector3(0, 0, 3)
            });
            _entityStore.AddComponent(cameraEntity, new CameraComponent(800f / 600f));

            _entityStore.Create(meshEntityId, out Entity meshEntity);
            _entityStore.AddComponent(meshEntity, new Transform());
            _entityStore.AddComponent(meshEntity, new MeshRender()
            {
                Mesh = _meshTestId,
                Material = _materialId
            });
        }

        private float _angle = 1;
        private void Window_OnUpdate(float dt)
        {
            _angle += dt * 10;

            _entityStore.GetComponent<Transform>(meshEntityId).Rotation = new Vector3(0, _angle, 0);

            assetLoadingQueue.LoadAll();
            resourceLoadingQueue.LoadAll();

            _updateSystems.ForEach(s => s.Update(_entityStore));
        }

        private void Window_OnRender()
        {
            window.ClearBuffers(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            renderer.Render();

            window.SwapBuffers();
        }

        private void Window_OnResize(EventArgsResize e)
        {
            _resizeSystems.ForEach(s => s.Resize(_entityStore, e.Width, e.Height));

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
