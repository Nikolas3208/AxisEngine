using AxisEngine.Assets;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Lighting;
using AxisEngine.Core.Resources;
using AxisEngine.ECS;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend;
using AxisEngine.OpenGLBackend.Resources;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Desktop;

namespace AxisEngine.Tests;

internal static partial class Program
{
    private static void TestLighting()
    {
        using var window = new NativeWindow(new NativeWindowSettings
        {
            StartVisible = false,
            ClientSize = new OpenTK.Mathematics.Vector2i(96, 96),
            APIVersion = new Version(3, 3)
        });
        window.MakeCurrent();
        Console.WriteLine(GL.GetString(StringName.Renderer) + " / " + GL.GetString(StringName.Version));
        using var assets = new AssetManager(".");
        using var resources = new ResourceManager(assets);
        using var renderer = new OpenGLRenderer(resources);
        OpenGLBackendFactory.RegisterRenderSystems(renderer);
        using var world = new World();
        var mesh = OpenGLBackendFactory.CreateQuad();
        resources.RegisterResource(mesh.Id, mesh);
        var material = Phong.CreateMaterial(resources);
        material.SetUniform("uSpecular", 0f);
        material.SetUniform("uAmbient", Vector3.Zero);

        byte[] Draw(int size = 96)
        {
            GL.Viewport(0, 0, size, size);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            LightSystem.Submit(world, renderer);
            renderer.Add(new MeshRenderCommand(mesh.Id, material.Id));
            renderer.Render();
            Check(GL.GetInteger(GetPName.DrawFramebufferBinding) == 0 &&
                  GL.GetInteger(GetPName.ReadFramebufferBinding) == 0, "Framebuffer state leaked");
            var pixel = new byte[4];
            GL.ReadPixels(size / 2, size / 2, 1, 1, PixelFormat.Rgba, PixelType.UnsignedByte, pixel);
            var error = GL.GetError();
            Check(error == ErrorCode.NoError, $"GL error {error}");
            Console.WriteLine($"RGB {pixel[0]}, {pixel[1]}, {pixel[2]}");
            return pixel;
        }

        var entity = world.CreateEntity();
        var sun = entity.Add(new DirectionLight { Color = Vector3.UnitX });
        var point = entity.Add(new PointLight { Color = Vector3.UnitY, Range = 2 });
        var spot = entity.Add(new SpotLight { Color = Vector3.UnitZ, Range = 2 });
        Check(Draw() is [> 240, > 55 and < 75, > 55 and < 75, _], "Three lights");
        sun.Direction = Vector3.UnitZ;
        point.Range = 0.5f;
        spot.Direction = Vector3.UnitX;
        Check(Draw(48) is [0, 0, 0, _], "Back face, range, cone");
        spot.Direction = -Vector3.UnitZ;
        Check(Draw(48) is [0, 0, > 50, _], "Spotlight after resize");
        spot.Enabled = false;
        point.Range = 5;
        Check(Draw() is [0, > 150, 0, _], "Disabled spot and point attenuation");
        point.Enabled = false;
        sun.Direction = -Vector3.UnitZ;
        material.SetUniform("uAlbedo", Vector3.Zero);
        material.SetUniform("uSpecular", 0.5f);
        Check(Draw() is [> 115 and < 130, 0, 0, _], "Phong specular highlight");
        material.SetUniform("uAlbedo", Vector3.One);
        world.Destroy(entity);
        Check(Draw() is [0, 0, 0, _], "Stale light uniforms");
        material.SetUniform("uAmbient", new Vector3(0.25f));
        Check(Draw() is [> 55, > 55, > 55, _], "Runtime material update");
    }
}
