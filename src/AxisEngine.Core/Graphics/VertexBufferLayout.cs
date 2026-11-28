namespace AxisEngine.Core.Graphics
{
    public struct VertexBufferLayout
    {

        //public Dictionary<VertexBufferType, VertexBufferElement> Elements { get;}
        public VertexBufferElement[] Elements;

        public VertexBufferLayout(params VertexBufferElement[] elements)
        {
            Elements = elements;
        }
    }
}
