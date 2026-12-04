using AxisEngine.ECS;

namespace AxisEngine.Core.Scenes
{
    public class Scene
    {
        private IEntityStore _entityStore;
        private List<ISystem> _systems;

        public Scene()
        {
            _entityStore = new EntityStore();
            _systems = new List<ISystem>();
        }

        public void Update(float dt)
        {
            _systems.ForEach(s => s.Update(_entityStore));
        }
    }
}
