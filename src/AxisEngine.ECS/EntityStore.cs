namespace AxisEngine.ECS
{
    public class EntityStore : IEntityStore
    {
        private HashSet<Entity> _entities;
        private Dictionary<Type, IComponentStore> _components;

        public EntityStore()
        {
            _entities = new HashSet<Entity>();
            _components = new Dictionary<Type, IComponentStore>();
        }

        private IComponentStore<T> GetOrCreateComponentStore<T>() where T : IComponent
        {
            if (_components.TryGetValue(typeof(T), out var components))
                return (IComponentStore<T>)components;

            var componentsStore = new ComponentStore<T>();

            _components.TryAdd(typeof(T), componentsStore);

            return componentsStore;
        }

        public void Create(out Entity entity)
        {
            entity = new Entity(Guid.NewGuid());

            _entities.Add(entity);
        }

        public void Create(Guid id, out Entity entity)
        {
            entity = new Entity(id);

            _entities.Add(entity);
        }

        public void AddComponent<T>(Guid id, T component) where T : IComponent
        {
            var store = GetOrCreateComponentStore<T>();

            store.AddComponent(id, component);
        }

        public void AddComponent<T>(Entity entity, T component) where T : IComponent
        {
            var store = GetOrCreateComponentStore<T>();

            store.AddComponent(entity.Id, component);
        }

        public T GetComponent<T>(Guid id) where T : IComponent
        {
            if(_components.TryGetValue(typeof(T), out var components))
            {
                if(components is IComponentStore<T> componentStore)
                {
                    if (componentStore.TryGetComponent(id, out T? component))
                        return component;
                }
            }

            throw new Exception($"Component with id {id} and type {typeof(T)} not found.");

        }

        public List<Guid> GetComponents<T1>() where T1 : IComponent
        {
            var store = GetOrCreateComponentStore<T1>();

            return store.GetEntities();
        }

        public List<Guid> GetComponents<T1, T2>()
            where T1 : IComponent
            where T2 : IComponent
        {
            var entities = GetComponents<T1>();

            var store = GetOrCreateComponentStore<T2>();

            return entities.Intersect(store.GetEntities()).ToList();
        }

        public List<Guid> GetComponents<T1, T2, T3>()
            where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent
        {
            var entities = GetComponents<T1, T2>();

            var store = GetOrCreateComponentStore<T3>();

            return entities.Intersect(store.GetEntities()).ToList();
        }
        public List<Guid> GetComponents<T1, T2, T3, T4>()
            where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent
            where T4 : IComponent
        {
            var entities = GetComponents<T1, T2, T3>();

            var store = GetOrCreateComponentStore<T4>();

            return entities.Intersect(store.GetEntities()).ToList();
        }

        public List<Guid> GetComponents<T1, T2, T3, T4, T5>()
            where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent
            where T4 : IComponent
            where T5 : IComponent
        {
            var entities = GetComponents<T1, T2, T3, T4>();

            var store = GetOrCreateComponentStore<T5>();

            return entities.Intersect(store.GetEntities()).ToList();
        }
    }
}
