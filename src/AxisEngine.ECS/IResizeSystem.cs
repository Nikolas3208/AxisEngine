namespace AxisEngine.ECS
{
    public interface IResizeSystem
    {
        public int Priority { get; }

        public  void Resize(IEntityStore entityStore, int width, int height);
    }
}
