using AxisEngine.Core.Common;
using AxisEngine.Core.Graphics;
using AxisEngine.Core.Graphics.Abstractions.Buffers;
using AxisEngine.Core.Graphics.Abstractions.Resources;
using AxisEngine.Core.Resources.Placeholders;
using AxisEngine.Mathematics;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.Resources
{
    public class OpenGLMesh : IGpuMesh
    {
        private OpenGLIndexBuffer? _indexBuffer;
        private List<IVertexBuffer> _vertexBuffers;

        internal bool OwnsBuffers { get; init; }
        private bool _disposed;
        public Guid Id { get; set; }
        public bool IsComplate { get; set; }

        public int VerticesCount { get; set; }
        public int IndicesCount => _indexBuffer?.Count ?? 0;

        public int Handle { get; }

        public OpenGLMesh(Guid id)
        {
            Id = id;

            _vertexBuffers = new List<IVertexBuffer>();

            Handle = GL.GenVertexArray();

        }

        public OpenGLMesh()
        {
            _vertexBuffers = new List<IVertexBuffer>();

            Handle = GL.GenVertexArray();

            Id = Guid.NewGuid();
        }

        public void AddVertexBuffer(IVertexBuffer buffer, VertexBufferLayout vertexBufferLayout)
        {
            if(buffer is null)
                throw new Exception("Buffer is null");

            if (buffer is not OpenGLVertexBuffer vertexBuffer)
                throw new Exception($"Buffer {buffer.Handle} is not OpenGLVertexBuffer.");

            Bind();
            vertexBuffer.Bind();
            _indexBuffer?.Bind();

            foreach(var element in vertexBufferLayout.Elements)
            {
                GL.VertexAttribPointer(element.Index, element.Size, VertexAttribPointerType.Float, false, element.Stride, element.Offset);
                GL.EnableVertexAttribArray(element.Index);
            }

            //_indexBuffer?.Unbind();
            //vertexBuffer.Unbind();
            //Unbind();

            _vertexBuffers.Add(vertexBuffer);

            VerticesCount += vertexBuffer.Count;
        }

        public void SetIndexBuffer(IIndexBuffer buffer)
        {
            if (buffer is null)
                throw new Exception("Buffer is null");

            if (buffer is not OpenGLIndexBuffer indexBuffer)
                throw new Exception($"Buffer {buffer.Handle} is not OpenGLIndexBuffer.");

            _indexBuffer = indexBuffer;

            Bind();               // VAO должен быть привязан
            _indexBuffer.Bind();  // EBO запоминается в состоянии VAO
        }

        public void Bind()
        {
            GL.BindVertexArray(Handle);
        }

        public void Unbind()
        {
            GL.BindVertexArray(0);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (OwnsBuffers)
            {
                Bind();
                _indexBuffer?.Dispose();
                foreach (var buffer in _vertexBuffers) buffer.Dispose();
            }
            if(Handle != 0)
            {
                GL.BindVertexArray(0);
                GL.DeleteVertexArray(Handle);
            }
        }
    }
}
