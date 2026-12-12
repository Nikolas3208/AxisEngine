using AxisEngine.Core.ECS.Components;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.ECS;
using System;
using System.Collections.Generic;
using System.Text;

namespace AxisEngine.Core.ECS.Systems
{
    public class PointLightSystem : IUpdateSystem
    {
        private readonly IRenderer _renderer;

        public int Priority => 2000;

        public PointLightSystem(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public void Update(IEntityStore entityStore)
        {
            var entities = entityStore.GetComponents<Transform, PointLight>();

            foreach (var entity in entities)
            {
                var transform = entityStore.GetComponent<Transform>(entity);
                var pointLight = entityStore.GetComponent<PointLight>(entity);

                _renderer.Add(new PointLightCommand(transform.Position, pointLight.Color * pointLight.Intesity,
                    pointLight.Constant, pointLight.Linear, pointLight.Quadratic));
            }
        }
    }
}
