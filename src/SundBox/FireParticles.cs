using AxisEngine.Core.ECS.Components;
using AxisEngine.ECS;
using AxisEngine.Mathematics;

namespace SundBox
{
    /// <summary>
    /// Искры над огнём. Фиксированный пул: сущности создаются один раз,
    /// "умершая" частица перерождается у источника.
    /// </summary>
    public class FireParticles
    {
        private class Particle
        {
            public Guid Id;
            public Vector3 Velocity;
            public float Age;
            public float Lifetime;
            public float Size;
        }

        private readonly IEntityStore _store;
        private readonly Guid _emitterId;
        private readonly List<Particle> _particles = new();

        private const float Buoyancy = 25f; // тяга горячего воздуха вверх
        private const float Drag = 1.2f;    // сопротивление воздуха

        public FireParticles(IEntityStore store, Guid emitterId, Guid meshId, Guid materialId, int count)
        {
            _store = store;
            _emitterId = emitterId;
            var origin = store.GetComponent<Transform>(emitterId).Position;

            for (int i = 0; i < count; i++)
            {
                var p = new Particle { Id = Guid.NewGuid() };

                store.Create(p.Id, out Entity entity);
                store.AddComponent(entity, new Transform());
                store.AddComponent(entity, new MeshRender()
                {
                    Mesh = meshId,
                    Materials = new Dictionary<string, Guid>() { ["CubeMaterial"] = materialId }
                });

                Respawn(p, store.GetComponent<Transform>(p.Id), origin);

                // разный стартовый возраст, чтобы искры не перерождались залпом
                p.Age = Range(0f, p.Lifetime);
                _particles.Add(p);
            }
        }

        public void Update(float dt)
        {
            var origin = _store.GetComponent<Transform>(_emitterId).Position;
            float damping = MathF.Exp(-Drag * dt);

            foreach (var p in _particles)
            {
                var transform = _store.GetComponent<Transform>(p.Id);

                p.Age += dt;
                if (p.Age >= p.Lifetime)
                {
                    Respawn(p, transform, origin);
                    continue;
                }

                p.Velocity = new Vector3(
                    p.Velocity.X * damping + Range(-60f, 60f) * dt, // турбулентность
                    p.Velocity.Y * damping + Buoyancy * dt,
                    p.Velocity.Z * damping + Range(-60f, 60f) * dt);

                transform.Position = new Vector3(
                    transform.Position.X + p.Velocity.X * dt,
                    transform.Position.Y + p.Velocity.Y * dt,
                    transform.Position.Z + p.Velocity.Z * dt);

                // искра уменьшается к концу жизни
                transform.Scale = new Vector3(p.Size * (1f - p.Age / p.Lifetime));
            }
        }

        private static void Respawn(Particle p, Transform transform, Vector3 origin)
        {
            p.Age = 0f;
            p.Lifetime = Range(0.6f, 1.8f);
            p.Size = Range(0.8f, 2.0f);
            p.Velocity = new Vector3(Range(-30f, 30f), Range(30f, 80f), Range(-30f, 30f));

            transform.Position = new Vector3(
                origin.X + Range(-4f, 4f),
                origin.Y + Range(0f, 6f),
                origin.Z + Range(-4f, 4f));
            transform.Rotation = new Vector3(Range(0f, 360f), Range(0f, 360f), Range(0f, 360f));
            transform.Scale = new Vector3(p.Size);
        }

        private static float Range(float min, float max) =>
            min + Random.Shared.NextSingle() * (max - min);
    }
}
