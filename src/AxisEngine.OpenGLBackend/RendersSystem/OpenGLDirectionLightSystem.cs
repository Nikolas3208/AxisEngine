using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Datas;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.OpenGLBackend.RendersSystem
{
    public class OpenGLDirectionLightSystem : IRenderSystem
    {
        private const int directionLightSize = 656;

        private readonly IUniformBuffer<DirectionLightsData> _directionLight;

        private readonly DirectionLightData[] _directionLightDatas;

        public OpenGLDirectionLightSystem()
        {
            _directionLight = new OpenGLUniformBuffer<DirectionLightsData>(directionLightSize, (int)UniformBufferPoint.DirectionalLight);

            _directionLightDatas = new DirectionLightData[10];
        }

        public Type SupportedDrawCommand => typeof(DirectionLightCommand);

        public RenderPass SupportedPass => RenderPass.DirectionLight;

        public int Priority => 2000;


        public void Render(IRenderer renderer, IResourceManager gpuResourceManager)
        {
            var commands = renderer.GetDrawCommands<DirectionLightCommand>();

            var data = new DirectionLightsData();
            int count = 0;

            foreach (var cmd in commands)
            {
                if (count >= DirectionLightsData.MaxLights)
                    break;

                data.Lights[count] = new DirectionLightData(cmd.Direction, cmd.Color);
                count++;
            }

            data.Count = count;

            _directionLight.SetData(data);
        }

        public void Dispose()
        {

        }
    }
}
