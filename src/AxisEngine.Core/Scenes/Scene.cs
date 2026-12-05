using AxisEngine.ECS;

namespace AxisEngine.Core.Scenes
{
    public class Scene
    {
        private IEntityStore _entityStore;
        private List<IUpdateSystem> _systems;

        public Scene()
        {
            _entityStore = new EntityStore();
            _systems = new List<IUpdateSystem>();
        }

        public void Update(float dt)
        {
            _systems.ForEach(s => s.Update(_entityStore));
        }
    }
}
