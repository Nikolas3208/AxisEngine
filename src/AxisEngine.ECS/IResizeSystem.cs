namespace AxisEngine.ECS
{
    public interface IResizeSystem
    {
        void Resize(IEntityStore entityStore, int width, int height);
    }
}
