using AxisEngine;
using AxisEngine.Core.Application;
using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Commands;
using AxisEngine.Core.Graphics.Lighting;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend;
using AxisEngine.OpenGLBackend.Resources;
using Matrix4x4 = System.Numerics.Matrix4x4;

namespace SundBox;

internal sealed class LightingDemo : Application
{
    private Guid _sphere, _material;
    private float _aspect = 800f / 600f;

    public LightingDemo() : base(new ApplicationOptions())
    {
        window.OnLoad += Load;
        window.OnResize += e =>
        {
            if (e.Size.X > 0 && e.Size.Y > 0) _aspect = (float)e.Size.X / e.Size.Y;
        };
        window.OnRender += Render;
    }

    private void Load()
    {
        window.ClearColor(new Color3(0.025f, 0.035f, 0.07f));
        var sphere = CreateSphere();
        resourceManager.RegisterResource(sphere.Id, sphere);
        _sphere = sphere.Id;

        var material = Phong.CreateMaterial(resourceManager);
        material.SetUniform("uAlbedo", new Vector3(0.72f, 0.8f, 0.94f));
        material.SetUniform("uViewPosition", new Vector3(0, 0, 5));
        material.SetUniform("uShininess", 64f);
        _material = material.Id;

        World.CreateEntity().Add(new DirectionLight
        {
            Direction = new Vector3(1, -1, -0.4f), Color = new Vector3(0.25f, 0.5f, 1)
        });
        var moving = World.CreateEntity();
        moving.Add(new PointLight { Color = new Vector3(1, 0.32f, 0.08f), Intensity = 2, Range = 4 });
        moving.Attach(new OrbitLight());
        World.CreateEntity().Add(new SpotLight
        {
            Position = new Vector3(2, 2, 1), Direction = new Vector3(-1, -1, -0.6f),
            Color = new Vector3(0.1f, 0.92f, 0.83f), Intensity = 2, Range = 6
        });
    }

    private void Render()
    {
        window.ClearBuffers(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        var viewProjection = Matrix4x4.CreateTranslation(0, 0, -5) *
            Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 4, _aspect, 0.1f, 100f);
        Draw(0, 0, 1);
        Draw(-1.65f, -0.35f, 0.53f);
        Draw(1.65f, 0.35f, 0.53f);
        renderer.Render();
        window.SwapBuffers();

        void Draw(float x, float y, float scale)
        {
            renderer.Add(new MeshRenderCommand(_sphere, _material)
            {
                Model = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateTranslation(x, y, 0),
                ViewProjection = viewProjection
            });
        }
    }

    private static OpenGLMesh CreateSphere()
    {
        const int rows = 48, columns = 96;
        var vertices = new List<Vertex>();
        var indices = new List<uint>();
        for (int row = 0; row <= rows; row++)
        {
            float theta = MathF.PI * row / rows;
            for (int column = 0; column <= columns; column++)
            {
                float phi = 2 * MathF.PI * column / columns;
                var normal = new Vector3(MathF.Sin(theta) * MathF.Cos(phi),
                    MathF.Cos(theta), MathF.Sin(theta) * MathF.Sin(phi));
                vertices.Add(new Vertex(normal, normal));
                if (row == rows || column == columns) continue;
                uint a = (uint)(vertices.Count - 1);
                uint b = a + columns + 1;
                indices.AddRange([a, a + 1, b, b, a + 1, b + 1]);
            }
        }
        return OpenGLBackendFactory.CreateMesh(vertices.ToArray(), indices.ToArray());
    }
}
