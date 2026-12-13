namespace AxisEngine.Core.Resources
{
    public sealed class PlaceholderRegistry : IDisposable
    {
        private readonly Dictionary<(Type, PlaceholderKind), Lazy<IResource>> _items = new();

        public void Set<T>(PlaceholderKind kind, Func<T> factory) where T : class, IResource
            => _items[(typeof(T), kind)] = new Lazy<IResource>(() => factory());

        public bool TryGet<T>(PlaceholderKind kind, out T? placeholder) where T : class, IResource
        {
            // Если Error-плейсхолдера нет, откатываемся на Loading
            if (_items.TryGetValue((typeof(T), kind), out var lazy) ||
                (kind == PlaceholderKind.Error && _items.TryGetValue((typeof(T), PlaceholderKind.Loading), out lazy)))
            {
                placeholder = (T)lazy.Value;
                return true;
            }

            placeholder = null;
            return false;
        }

        public void Dispose()
        {
            foreach (var item in _items.Values)
                if (item.IsValueCreated) item.Value.Dispose();
            _items.Clear();
        }
    }
}
