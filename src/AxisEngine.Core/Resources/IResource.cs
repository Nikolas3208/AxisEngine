namespace AxisEngine.Core.Resources
{
    public interface IResource : IDisposable
    {
        public Guid Id { get; set; }
    }
}
