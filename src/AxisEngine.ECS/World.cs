namespace AxisEngine.ECS;

public sealed class World : IDisposable
{
    private readonly List<Entity> _entities = new();
    private Entity[]? _snapshot;
    private bool _disposed;

    public World() => Entities = _entities.AsReadOnly();
    public IReadOnlyList<Entity> Entities { get; }

    public Entity CreateEntity()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var entity = new Entity();
        _entities.Add(entity);
        _snapshot = null;
        return entity;
    }

    public bool Destroy(Entity entity)
    {
        if (!_entities.Remove(entity)) return false;
        _snapshot = null;
        entity.Destroy();
        return true;
    }

    public void Update(float deltaTime)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        foreach (var entity in _snapshot ??= _entities.ToArray())
            if (!entity.IsDestroyed) entity.Update(deltaTime);
    }

    public void Dispose()
    {
        _disposed = true;
        while (_entities.Count > 0) Destroy(_entities[^1]);
    }
}
