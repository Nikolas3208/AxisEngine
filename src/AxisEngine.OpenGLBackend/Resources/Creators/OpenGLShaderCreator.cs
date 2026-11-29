using AxisEngine.Core.Assets.Abstractions;
using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Resources;
using OpenTK.Graphics.OpenGL4;

namespace AxisEngine.OpenGLBackend.Resources.Creators
{
    public class OpenGLShaderCreator : IResourceCreator
    {
        public Type SupportedType => typeof(ShaderAsset);

        public IResource Create(IAsset asset, IResourceManager resourceManager)
        {
            if (asset is not ShaderAsset shaderAsset)
                throw new Exception($"Filed to create Shader. Asset is not {nameof(ShaderAsset)}.");

            var shaderData = shaderAsset.ShaderData;

            int handle = GL.CreateProgram();

            // Ккомпиляция вершинного шейдера
            int shaderVert = CreateShader(ShaderType.VertexShader, shaderData.VertSource);

            // Компиляция фрагментного шейдера
            int shaderFrag = CreateShader(ShaderType.FragmentShader, shaderData.FragSource);

            ///TODO: Геометрический шейдер.

            // Загрузка и компиляция геометрического шейдера (если указан)
            //if(string.IsNullOrEmpty(shaderData.GeomSource))
            //{
            //    int shaderGeom = CreateShader(ShaderType.GeometryShader, shaderData.GeomSource);
            //}

            // Присоединение шейдеров к программе
            GL.AttachShader(handle, shaderVert);
            //GL.AttachShader(handle, shaderGeom);
            GL.AttachShader(handle, shaderFrag);

            // Линковка программы
            LinkProgram(handle);

            // Отсоединение и удаление шейдеров после линковки
            GL.DetachShader(handle, shaderFrag);
            GL.DetachShader(handle, shaderVert);
            //GL.DetachShader(handle, shaderGeom);

            GL.DeleteShader(shaderFrag);
            GL.DeleteShader(shaderVert);
            //GL.DeleteShader(shaderGeom);

            return new OpenGLShader(asset.Id, handle);
        }

        private void LinkProgram(int handle)
        {
            GL.LinkProgram(handle);

            GL.GetProgram(handle, GetProgramParameterName.LinkStatus, out var status);
            if (status != (int)All.True)
            {
                var log = GL.GetProgramInfoLog(handle);
                throw new Exception($"Ошибка при линковке программы ({handle}).\n\n{log}");
            }
        }

        private int CreateShader(ShaderType shaderType, string source)
        {
            int shader = GL.CreateShader(shaderType);

            GL.ShaderSource(shader, source);

            CompileShader(shader);

            return shader;
        }

        private void CompileShader(int shader)
        {
            GL.CompileShader(shader);

            GL.GetShader(shader, ShaderParameter.CompileStatus, out var status);
            if (status != (int)All.True)
            {
                var log = GL.GetShaderInfoLog(shader);
                throw new Exception($"Ошибка при компиляции шейдера ({shader}).\n\n{log}");
            }
        }
    }
}
