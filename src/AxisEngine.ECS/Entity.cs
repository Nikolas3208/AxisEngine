namespace AxisEngine.ECS;

public sealed class Entity
{
    private readonly Dictionary<Type, IComponent> _components = new();
    private readonly List<EntityScript> _scripts = new();
    private EntityScript[]? _snapshot;
    public bool IsDestroyed { get; private set; }

    public T Add<T>(T component) where T : class, IComponent
    {
        ObjectDisposedException.ThrowIf(IsDestroyed, this);
        ArgumentNullException.ThrowIfNull(component);
        _components.Add(typeof(T), component);
        return component;
    }

    public T? Get<T>() where T : class, IComponent
        => _components.GetValueOrDefault(typeof(T)) as T;

    public bool Remove<T>() where T : class, IComponent => _components.Remove(typeof(T));

    public T Attach<T>(T script) where T : EntityScript
    {
        ObjectDisposedException.ThrowIf(IsDestroyed, this);
        ArgumentNullException.ThrowIfNull(script);
        script.Bind(this);
        _scripts.Add(script);
        _snapshot = null;
        return script;
    }

    public bool Detach(EntityScript script)
    {
        if (!_scripts.Remove(script)) return false;
        _snapshot = null;
        script.OnDestroy();
        return true;
    }

    internal void Update(float deltaTime)
    {
        // Callbacks may detach themselves or destroy the entity.
        if (_scripts.Count == 0) return;
        foreach (var script in _snapshot ??= _scripts.ToArray())
        {
            if (!script.Enabled || !_scripts.Contains(script)) continue;
            script.StartOnce();
            if (script.Enabled && _scripts.Contains(script)) script.OnUpdate(deltaTime);
        }
    }

    internal void Destroy()
    {
        IsDestroyed = true;
        while (_scripts.Count > 0) Detach(_scripts[^1]);
        _components.Clear();
    }
}
