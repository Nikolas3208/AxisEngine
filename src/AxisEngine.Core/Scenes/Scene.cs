using AxisEngine.ECS;

namespace AxisEngine.Core.Scenes
{
    public class Scene
    {
        private IEntityStore _entityStore;
        private List<IUpdateSystem> _updateSystems;
        private List<IResizeSystem> _resizeSystems;

        public Scene()
        {
            _entityStore = new EntityStore();

            _updateSystems = new List<IUpdateSystem>();
            _resizeSystems = new List<IResizeSystem>();
        }

        public void Update(float dt)
        {
            _updateSystems.ForEach(s => s.Update(_entityStore));
        }
    }
}
