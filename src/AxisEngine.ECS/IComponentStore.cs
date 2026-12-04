namespace AxisEngine.ECS
{
    public interface IComponentStore
    {
        public bool HasComponent(Guid id);

        public List<Guid> GetEntities();
    }

    public interface IComponentStore<T> : IComponentStore where T : IComponent
    {
        public void AddComponent(Guid id, T component);
        public bool TryGetComponent(Guid id, out T? component);
        public void RemoveComponent(Guid id);
    }
}
