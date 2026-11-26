namespace AxisEngine.Core.Resources
{
    public interface IResource : IDisposable
    {
        public Guid Id { get; set; }

        public bool IsComplate { get; set; }
    }
}
