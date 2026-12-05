namespace AxisEngine.ECS
{
    public interface IUpdateSystem
    {
        void Update(IEntityStore entityStore);
    }
}
