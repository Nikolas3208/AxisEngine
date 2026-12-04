namespace AxisEngine.ECS
{
    public struct Entity
    {
        public Guid Id { get; } = Guid.Empty;

        public Entity(Guid id)
        {
            Id = id;
        }
    }
}
