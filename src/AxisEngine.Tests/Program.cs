using AxisEngine.ECS;

namespace AxisEngine.Tests;

internal static partial class Program
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Main(string[] args)
    {
        TestScripts();
        TestMaterial();
        if (args.Contains("--gl")) TestLighting();
        Console.WriteLine("All requested checks passed.");
    }

    private sealed class Counter : IComponent { public float Time; }

    private sealed class Script : EntityScript
    {
        public int Starts, Stops;
        public bool SelfDetach;
        protected override void OnStart() => Starts++;
        protected override void OnUpdate(float deltaTime)
        {
            Entity.Get<Counter>()!.Time += deltaTime;
            if (SelfDetach) Entity.Detach(this);
        }
        protected override void OnDestroy() => Stops++;
    }

    private static void TestScripts()
    {
        using var world = new World();
        var entity = world.CreateEntity();
        var counter = entity.Add(new Counter());
        var a = entity.Attach(new Script { SelfDetach = true });
        var b = entity.Attach(new Script { Enabled = false });
        world.Update(0.5f);
        Check(a.Stops == 1 && b.Starts == 0, "Self-detach or disabled script");
        b.Enabled = true;
        world.Update(1);
        world.Update(1);
        Check(counter.Time == 2.5f && b.Starts == 1, "Start and per-frame updates");
        Check(world.Destroy(entity) && !world.Destroy(entity) && b.Stops == 1, "Script teardown");
    }
}
