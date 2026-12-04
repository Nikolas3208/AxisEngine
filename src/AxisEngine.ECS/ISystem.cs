namespace AxisEngine.ECS
{
    public interface ISystem
    {
        void Update(IEntityStore entityStore);
    }
}
