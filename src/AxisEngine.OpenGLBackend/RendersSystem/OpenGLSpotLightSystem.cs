using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Datas;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.OpenGLBackend.RendersSystem
{
    public class OpenGLSpotLightSystem : IRenderSystem
    {
        private const int directionLightSize = 656;

        private readonly IUniformBuffer<SpotLightsData> _spotLights;

        public OpenGLSpotLightSystem()
        {
            _spotLights = new OpenGLUniformBuffer<SpotLightsData>(directionLightSize, (int)UniformBufferPoint.SpotLight);
        }

        public Type SupportedDrawCommand => typeof(DirectionLightCommand);

        public RenderPass SupportedPass => RenderPass.DirectionLight;

        public int Priority => 2000;

        public void Render(IRenderer renderer, IResourceManager gpuResourceManager)
        {
            var commands = renderer.GetDrawCommands<SpotLightCommand>();

            var data = new SpotLightsData();
            int count = 0;

            foreach (var cmd in commands)
            {
                if (count >= SpotLightsData.MaxLights)
                    break;

                data.Lights[count] = new SpotLightData(cmd.Position, cmd.Direction, cmd.Color, cmd.Constant, cmd.Linear, cmd.Quadratic, cmd.CutOff, cmd.OuterCutOff);
                count++;
            }

            data.Count = count;

            _spotLights.SetData(data);
        }

        public void Dispose()
        {

        }
    }
}
