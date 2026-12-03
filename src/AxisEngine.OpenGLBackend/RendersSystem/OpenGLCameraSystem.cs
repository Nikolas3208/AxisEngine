using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Renderer;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Datas;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;

namespace AxisEngine.OpenGLBackend.RendersSystem
{
    public class OpenGLCameraSystem : IRenderSystem
    {
        private IUniformBuffer<CameraData> _cameraUniformBuffer;

        public Type SupportedDrawCommand => typeof(CameraCommand);

        public int Priority => 100;

        public OpenGLCameraSystem()
        {
            _cameraUniformBuffer = new OpenGLUniformBuffer<CameraData>(UniformBufferPoint.Camera);
        }

        public void Render(IReadOnlyList<IDrawCommand> drawCommands, IResourceManager gpuResourceManager)
        {
            foreach(var cmd in drawCommands)
            {
                if (cmd is not CameraCommand cameraCommand)
                    continue;

                _cameraUniformBuffer.SetData(new CameraData(cameraCommand.Projection, cameraCommand.View, cameraCommand.CameraPos));
            }
        }

        public void Dispose()
        {
            _cameraUniformBuffer.Dispose();
        }
    }
}
