namespace AxisEngine.Core.Resources.Placeholders;

public static class PlaceholderShaderSources
{
    public const string Vertex = @"#version 420 core

layout(location = 0) in vec3 aPos;
layout(location = 1) in vec3 aNormal;
layout(location = 2) in vec2 aTexCoord;


struct VertexData {
    vec3 position;
    vec2 texCoords;
    vec3 normal;
    vec3 cameraPos;
};

layout (std140, binding = 1) uniform u_Camera
{
    mat4 projection;
    mat4 view;
    vec3 cameraPos;
};

uniform mat4 u_Model;

out VertexData vs_VertexData;

void main(void)
{
    gl_Position = projection * view * u_Model * vec4(aPos, 1.0);

    vs_VertexData.position = aPos;
    vs_VertexData.texCoords = aTexCoord;
    vs_VertexData.normal = aNormal;
    vs_VertexData.cameraPos = cameraPos;
}";

    public const string Fragment = @"#version 420 core

struct VertexData {
    vec3 position;
    vec2 texCoords;
    vec3 normal;
    vec3 cameraPos;
};

struct Material {
    sampler2D diffuseMap;
};

in VertexData vs_VertexData;

uniform Material u_Material;

out vec4 FragColor;

void main()
{
    FragColor = texture(u_Material.diffuseMap, vs_VertexData.texCoords);
}";
}