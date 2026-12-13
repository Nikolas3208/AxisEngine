namespace AxisEngine.ECS;

public abstract class EntityScript
{
    private bool _started;
    public Entity Entity { get; private set; } = null!;
    public bool Enabled { get; set; } = true;

    internal void Bind(Entity owner)
    {
        if (Entity != null)
            throw new InvalidOperationException("Create a separate script instance for each attachment.");
        Entity = owner;
    }

    internal void StartOnce()
    {
        if (_started) return;
        _started = true;
        OnStart();
    }

    protected virtual void OnStart() { }
    protected internal virtual void OnUpdate(float deltaTime) { }
    protected internal virtual void OnDestroy() { }
}
