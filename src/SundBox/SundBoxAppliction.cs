using AxisEngine;
using AxisEngine.Assets.Importers;
using AxisEngine.Core.Application;
using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.ECS.Systems;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.ECS;
using AxisEngine.Mathematics;
using OpenTK.Graphics.OpenGL4;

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
        private Guid cameraEntityId = Guid.NewGuid();

        private Guid leaf = Guid.Parse("04f21934-a3fb-4439-ba5d-4b4be3df746f");
        private Guid vase_round = Guid.Parse("349cf4fc-250e-4d87-a45f-59698f79ea69");
        private Guid Material__57 = Guid.Parse("28655e7e-7136-47e4-b29e-3316498a860b");
        private Guid Material__298 = Guid.Parse("98d5e8c1-7ee5-40b6-9b8f-b6a06e7b425b");
        private Guid Default = Guid.Parse("de72c911-cef6-4ae3-85ae-581ffc5cac9e");
        private Guid bricks = Guid.Parse("feb86b7e-8311-4f9e-b3d3-b9372d86f998");
        private Guid arch = Guid.Parse("2822e15a-719b-433a-a140-055c45e2ee90");
        private Guid ceiling = Guid.Parse("2856e4c5-1115-43a6-a4f7-fdfa9f55ee69");
        private Guid column_a = Guid.Parse("84e28b85-275d-4b53-8ad7-fafe2803558e");
        private Guid floor = Guid.Parse("2b2b9201-c874-4cd3-8385-5fe06521d73f");
        private Guid column_c = Guid.Parse("1c884930-2310-49aa-87d5-20c2a88f89e5");
        private Guid details = Guid.Parse("8da1478f-82f7-4fed-953c-40a538d31bac");
        private Guid column_b = Guid.Parse("b0007c98-7e3c-4c53-a8de-9a611792e75b");
        private Guid Material__47 = Guid.Parse("57298be0-78e9-443d-ab5b-85cfd188b5df");
        private Guid flagpole = Guid.Parse("6022919e-afb7-418b-9827-a316f3653f56");
        private Guid fabric_e = Guid.Parse("3c4ea0c2-ec41-419d-951f-84cfd4f88b11");
        private Guid fabric_d = Guid.Parse("fbb3a17e-4446-430c-85b9-12dbaabf158a");
        private Guid fabric_a = Guid.Parse("876f1c48-7f23-4c84-a499-d5d9582c1fb9");
        private Guid fabric_g = Guid.Parse("6b982393-f58a-4cae-b821-6b4412a9a45f");
        private Guid fabric_c = Guid.Parse("3c818770-f843-4c80-b51a-d481fe7aa2b2");
        private Guid fabric_f = Guid.Parse("892c5dee-d637-4ec2-a6d0-2f862f801a45");
        private Guid chain = Guid.Parse("3888b2ce-bc7d-4453-b52a-cc6f0d3552cc");
        private Guid vase_hanging = Guid.Parse("07ab8403-6637-48e0-9ee5-21461a0338be");
        private Guid vase = Guid.Parse("f54b0d07-3af2-44d6-a414-eb6188478a2b");
        private Guid Material__25 = Guid.Parse("0e6e8c3f-a46e-4ddd-a92b-9ecf6bec243b");
        private Guid roof = Guid.Parse("e6623873-09f4-4e41-9026-ec9d2ff934b4");

        private Guid _meshId = Guid.Parse("86023235-329a-42b8-a1e4-2d81eb9a7762");
        private Guid _meshTestId = Guid.Parse("3c219e11-1535-4de6-bdc9-c6bb15696067");
        private Guid _meshSponze = Guid.Parse("f96b2ee8-5488-408b-833c-8a39a32bba2a");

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

            _entityStore.Create(cameraEntityId, out Entity cameraEntity);
            _entityStore.AddComponent(cameraEntity, new Transform()
            {
                Position = new Vector3(0, 800, 800)
            });
            _entityStore.AddComponent(cameraEntity, new CameraComponent(1920f / 1080f));

            _entityStore.Create(meshEntityId, out Entity meshEntity);
            _entityStore.AddComponent(meshEntity, new Transform()
            {
                Scale = new Vector3(6f)
            });
            _entityStore.AddComponent(meshEntity, new MeshRender()
            {
                Mesh = _meshSponze,
                Materials = new Dictionary<string, Guid>()
                {
                    ["leaf"] = leaf,
                    ["vase_round"] = vase_round,
                    ["Material__57"] = Material__57,
                    ["Material__298"] = Material__298,
                    ["16___Default"] = Default,
                    ["bricks"] = bricks,
                    ["arch"] = arch,
                    ["ceiling"] = ceiling,
                    ["column_a"] = column_a,
                    ["floor"] = floor,
                    ["column_c"] = column_c,
                    ["details"] = details,
                    ["column_b"] = column_b,
                    ["Material__47"] = Material__47,
                    ["flagpole"] = flagpole,
                    ["fabric_e"] = fabric_e,
                    ["fabric_d"] = fabric_d,
                    ["fabric_a"] = fabric_a,
                    ["fabric_g"] = fabric_g,
                    ["fabric_c"] = fabric_c,
                    ["fabric_f"] = fabric_f,
                    ["chain"] = chain,
                    ["vase_hanging"] = vase_hanging,
                    ["vase"] = vase,
                    ["Material__25"] = Material__25,
                    ["roof"] = roof
                }
            });

            GL.Enable(EnableCap.DepthTest);
        }

        private float _angle = 0;
        private void Window_OnUpdate(float dt)
        {
            _angle += dt * 10;

            if (_angle > 360)
                _angle = 0;

            //_entityStore.GetComponent<Transform>(cameraEntityId)
            _entityStore.GetComponent<Transform>(meshEntityId).Rotation = new Vector3(0, _angle, 0);

            assetLoadingQueue.LoadAll();
            resourceLoadingQueue.LoadAll();

            _updateSystems.ForEach(s => s.Update(_entityStore));
        }

        private void Window_OnRender()
        {
            window.ClearBuffers(AxisEngine.Core.Graphics.ClearBufferMask.ColorBufferBit | AxisEngine.Core.Graphics.ClearBufferMask.DepthBufferBit);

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
