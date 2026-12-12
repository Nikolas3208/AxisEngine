using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Datas;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.OpenGLBackend.RendersSystem
{
    public class OpenGLPointLightSystem : IRenderSystem
    {
        private const int directionLightSize = 496;

        private readonly IUniformBuffer<PointLightsData> _pointLIghts;

        public OpenGLPointLightSystem()
        {
            _pointLIghts = new OpenGLUniformBuffer<PointLightsData>(directionLightSize, (int)UniformBufferPoint.PointLight);
        }

        public Type SupportedDrawCommand => typeof(DirectionLightCommand);

        public RenderPass SupportedPass => RenderPass.DirectionLight;

        public int Priority => 2000;

        public void Render(IRenderer renderer, IResourceManager gpuResourceManager)
        {
            var commands = renderer.GetDrawCommands<PointLightCommand>();

            var data = new PointLightsData();
            int count = 0;

            foreach (var cmd in commands)
            {
                if (count >= PointLightsData.MaxLights)
                    break;

                data.Lights[count] = new PointLightData(cmd.Position, cmd.Color, cmd.Constant, cmd.Linear, cmd.Quadratic);
                count++;
            }

            data.Count = count;

            _pointLIghts.SetData(data);
        }

        public void Dispose()
        {

        }
    }
}
