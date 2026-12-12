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

        public RenderPass SupportedPass { get; }

        public int Priority => 1000;

        public OpenGLCameraSystem()
        {
            _cameraUniformBuffer = new OpenGLUniformBuffer<CameraData>(CameraData.SizeInByte, (int)UniformBufferPoint.Camera);
        }

        public void Render(IRenderer renderer, IResourceManager gpuResourceManager)
        {
            var drawCommands = renderer.GetDrawCommands<CameraCommand>();

            foreach(var cmd in drawCommands)
            {
                _cameraUniformBuffer.SetData(new CameraData(cmd.Projection, cmd.View, cmd.CameraPos));
            }
        }

        public void Dispose()
        {
            _cameraUniformBuffer.Dispose();
        }
    }
}
