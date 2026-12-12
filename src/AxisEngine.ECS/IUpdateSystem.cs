namespace AxisEngine.ECS
{
    public interface IUpdateSystem
    {
        public int Priority { get; }

        public void Update(IEntityStore entityStore);
    }
}
