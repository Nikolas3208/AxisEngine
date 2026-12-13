using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace AxisEngine.Core.ECS.Systems
{
    public class SpotLightSystem : IUpdateSystem
    {
        private readonly IRenderer _renderer;

        public int Priority => 2000;

        public SpotLightSystem(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, SpotLight>();

            foreach (var entity in entities)
            {
                var transform = entityStore.GetComponent<Transform>(entity);
                var spotLight = entityStore.GetComponent<SpotLight>(entity);

                _renderer.Add(new SpotLightCommand(transform.Position, Vector3.CreateDirection(transform.Rotation), spotLight.Color * spotLight.Intesity,
                    spotLight.Constant, spotLight.Linear, spotLight.Quadratic, spotLight.CutOff, spotLight.OuterCutOff));
            }
        }
    }
}
