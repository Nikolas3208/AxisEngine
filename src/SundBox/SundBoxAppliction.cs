using AxisEngine;
using AxisEngine.Assets.Importers;
using AxisEngine.Core.Application;
using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.ECS.Systems;
using AxisEngine.Core.Graphics.Events;
using AxisEngine.ECS;
using AxisEngine.Mathematics;
using SundBox.Systems;

namespace SundBox
{
    public class SundBoxAppliction : Application
    {
        private IEntityStore _entityStore;
        private List<IUpdateSystem> _updateSystems;
        private List<IResizeSystem> _resizeSystems;

        public SundBoxAppliction(ApplicationOptions options) : base(options)
        {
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
        private Guid details = Guid.Parse("96d33718-dff4-468a-9d5e-dcaf4f75d9bf");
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

        private Guid _dirLight = Guid.NewGuid();
        private Guid _pointLight = Guid.NewGuid();
        private Guid _pointLight2 = Guid.NewGuid();

        private Vector3 _pointLightPosition = new Vector3(485, 135, -150);
        //private Vector3 _pointLightPosition2 = new Vector3(485, 135, 100);

        private FireParticles _fire1;
        private FireParticles _fire2;

        protected override void OnLoad()
        {
            assetLoadingQueue.RegisterAssetImporter(new ShaderImporter());
            assetLoadingQueue.RegisterAssetImporter(new Texture2DImporter());
            assetLoadingQueue.RegisterAssetImporter(new MaterialImporter());
            assetLoadingQueue.RegisterAssetImporter(new ObjImporter());

            assetManager.LoadAllMetaData();

            _updateSystems.Add(new CameraController());
            _updateSystems.Add(new CameraSystem(renderer));
            _updateSystems.Add(new DirectionLightSystem(renderer));
            _updateSystems.Add(new PointLightSystem(renderer));
            _updateSystems.Add(new SpotLightSystem(renderer));
            _updateSystems.Add(new MeshRenderSystem(renderer));

            _resizeSystems.Add(new CameraResizeSystem());

            _entityStore.Create(cameraEntityId, out Entity cameraEntity);
            _entityStore.AddComponent(cameraEntity, new Transform()
            {
                Position = new Vector3(0, 0, 3)
            });
            _entityStore.AddComponent(cameraEntity, new CameraComponent(1920f / 1080f));
            //_entityStore.AddComponent(cameraEntity, new SpotLight()
            //{
            //    Color = new Color3(1f),
            //    Intesity = 1f,
            //    Constant = 1f,
            //    Linear = 0.0045f,
            //    Quadratic = 0.000075f,
            //    CutOff = MathF.Cos(MathHelp.DegreesToRadians(2.5f)),
            //    OuterCutOff = MathF.Cos(MathHelp.DegreesToRadians(15.5f))
            //});

            _entityStore.Create(meshEntityId, out Entity sponzaEntity);
            _entityStore.AddComponent(sponzaEntity, new Transform());
            _entityStore.AddComponent(sponzaEntity, new MeshRender()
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

            _entityStore.Create(_pointLight, out Entity pointLight);
            _entityStore.AddComponent(pointLight, new Transform()
            {
                Position = _pointLightPosition,
                Rotation = new Vector3(-90, 0, 0),
                Scale = new Vector3(10)
            });
            _entityStore.AddComponent(pointLight, new MeshRender()
            {
                Mesh = _meshId,
                Materials = new Dictionary<string, Guid>()
                {
                    ["CubeMaterial"] = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6")
                }

            });
            _entityStore.AddComponent(pointLight, new DirectionLight()
            {
                Color = new Color3(1),
                Intensity = 1f,
            });

            //_entityStore.Create(_pointLight2, out Entity pointLight2);
            //_entityStore.AddComponent(pointLight2, new Transform()
            //{
            //    Position = _pointLightPosition2,
            //    Rotation = new Vector3(Random.Shared.Next(-360, 360), 0, 0),
            //    Scale = new Vector3(10)
            //});
            ////_entityStore.AddComponent(pointLight2, new MeshRender()
            ////{
            ////    Mesh = _meshId,
            ////    Materials = new Dictionary<string, Guid>()
            ////    {
            ////        ["CubeMaterial"] = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6")
            ////    }

            ////});
            //_entityStore.AddComponent(pointLight2, new PointLight()
            //{
            //    Color = new Color3(2.0f, 1.45f, 0.85f),
            //    Intesity = 40f,
            //    Constant = 1f,
            //    Linear = 0.0015f,
            //    Quadratic = 0.00001f
            //});

            //var cubeMaterial = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6");
            //_fire1 = new FireParticles(_entityStore, _pointLight, _meshId, cubeMaterial, 160);
            //_fire2 = new FireParticles(_entityStore, _pointLight2, _meshId, cubeMaterial, 160);

            //_entityStore.Create(_dirLight, out Entity directionLight2);
            //_entityStore.AddComponent(directionLight2, new Transform()
            //{
            //    Position = new Vector3(0, 100, 0),
            //    Scale = new Vector3(10)
            //});
            //_entityStore.AddComponent(directionLight2, new MeshRender()
            //{
            //    Mesh = _meshId,
            //    Materials = new Dictionary<string, Guid>()
            //    {
            //        ["CubeMaterial"] = Guid.Parse("b68dcf72-5f97-4ac8-b56a-0f3c771da6d6")
            //    }

            //});
            //_entityStore.AddComponent(directionLight2, new DirectionLight()
            //{
            //    Ambient = new Color3(0.2f),
            //    Diffuse = new Color3(0.5f),
            //    Specular = new Color3(0.3f)
            //});
        }

        private void Fire(Vector3 baseFirePos, float time, float speed, out Vector3 currentLightPos, out Color3 newColor)
        {
            float t = time * speed;

            float noise1 = MathF.Sin(t * 7.3f);
            float noise2 = MathF.Sin(t * 13.7f + 1.5f) * 0.5f;
            float noise3 = MathF.Sin(t * 23.1f + 3.1f) * 0.25f;

            float flicker = (noise1 + noise2 + noise3) / 1.75f;

            // Позицию тоже считаем от замедленного времени t
            Vector3 offset = new Vector3(
                MathF.Sin(t * 11.0f) * 0.04f,
                flicker * 0.05f,
                MathF.Cos(t * 9.5f) * 0.04f
            );

            currentLightPos = baseFirePos + offset;

            // 2. Интенсивность (например, колеблется от 0.85 до 1.15)
            float intensity = 1.0f + flicker * 0.15f;

            // 3. Сдвиг цвета от темно-оранжевого к яркому желто-оранжевому
            Vector3 baseColor = new Vector3(1.0f, 0.45f, 0.1f);
            Vector3 brightColor = new Vector3(1.0f, 0.75f, 0.3f);
            float colorFactor = (flicker + 1.0f) * 0.5f; // переводим в [0 .. 1]
            Vector3 currentColor = Vector3.Lerp(baseColor, brightColor, colorFactor) * intensity;

            newColor = new Color3(currentColor.X, currentColor.Y, currentColor.Z);
        }
        public float angle;
        public float angle2;
        protected override void OnUpdate(float dt)
        {
            base.OnUpdate(dt);

            angle += dt * 10;

            //if (angle > 360)
                //angle = 0;

            angle2 += dt * 3;

            if (angle2 > 360)
                angle2 = -360;

            var transform = _entityStore.GetComponent<Transform>(_pointLight);

            transform.Rotation = new Vector3(0, angle, 0);
            //var pointLight = _entityStore.GetComponent<PointLight>(_pointLight);
            //var transform2 = _entityStore.GetComponent<Transform>(_pointLight2);
            //var pointLight2 = _entityStore.GetComponent<PointLight>(_pointLight2);


            //Fire(_pointLightPosition, Time.TotalTime, 0.47f, out var currentLightPos, out Color3 newColor);
            //Fire(_pointLightPosition2, Time.TotalTime, 0.35f, out var currentLightPos2, out Color3 newColor2);

            //transform.Position = currentLightPos;
            //pointLight.Color = newColor;

            //transform2.Position = currentLightPos2;
            //pointLight2.Color = newColor2;

            //_fire1.Update(dt);
            //_fire2.Update(dt);

            assetLoadingQueue.LoadAll();
            resourceLoadingQueue.LoadAll();

            var sortedSystems = _updateSystems.OrderBy(s => s.Priority).ToList();

            sortedSystems.ForEach(s => s.Update(_entityStore));
        }

        protected override void OnRender()
        {
            base.OnRender();

            window.ClearBuffers(AxisEngine.Core.Graphics.ClearBufferMask.ColorBufferBit | AxisEngine.Core.Graphics.ClearBufferMask.DepthBufferBit);

            renderer.Render();

            window.SwapBuffers();
        }

        protected override void OnResize(EventArgsResize e)
        {
            base.OnResize(e);

            _resizeSystems.ForEach(s => s.Resize(_entityStore, e.Width, e.Height));

            renderer.Resize(e.Width, e.Height);
        }

        protected override void OnClose()
        {
            base.OnClose();
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
