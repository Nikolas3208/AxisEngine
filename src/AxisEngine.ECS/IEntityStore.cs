namespace AxisEngine.ECS
{
    public interface IEntityStore
    {
        public void Create(out Entity entity);
        public void Create(Guid id, out Entity entity);

        public void AddComponent<T>(Guid id, T component) where T : IComponent;
        public void AddComponent<T>(Entity entity, T component) where T : IComponent;

        public T GetComponent<T>(Guid id) where T : IComponent;

        public List<Guid> GetComponents<T1>() where T1 : IComponent;
        public List<Guid> GetComponents<T1, T2>() where T1 : IComponent
            where T2 : IComponent;
        public List<Guid> GetComponents<T1, T2, T3>() where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent;
        public List<Guid> GetComponents<T1, T2, T3, T4>() where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent
            where T4 : IComponent;
        public List<Guid> GetComponents<T1, T2, T3, T4, T5>() where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent
            where T4 : IComponent
            where T5 : IComponent;

    }
}
