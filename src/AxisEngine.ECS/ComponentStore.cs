namespace AxisEngine.ECS
{
    public class ComponentStore<T> : IComponentStore<T> where T : IComponent
    {
        private Dictionary<Guid, T> _components;

        public ComponentStore()
        {
            _components = new Dictionary<Guid, T>();
        }

        public void AddComponent(Guid id, T component)
        {
            _components.TryAdd(id, component);
        }

        public bool TryGetComponent(Guid id, out T? component)
        {
            return _components.TryGetValue(id, out component);
        }

        public bool HasComponent(Guid id)
        {
            return _components.ContainsKey(id);
        }

        public void RemoveComponent(Guid id)
        {
            _components.Remove(id);
        }

        public List<Guid> GetEntities() => _components.Keys.ToList();
    }
}
