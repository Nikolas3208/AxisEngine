namespace AxisEngine.Core.Resources.Placeholders;

public static class PlaceholderShaderSources
{
    public const string Vertex = @"#version 330 core
layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec3 aNormal;
layout(location = 2) in vec2 aTexCoord;

out vec2 TexCoords;

void main()
{
    gl_Position = vec4(aPosition, 1.0);

    TexCoords = aTexCoord;
}";

    public const string Fragment = @"#version 330 core
out vec4 FragColor;

struct Material {
    sampler2D diffuse;

    vec3 color;
};

in vec2 TexCoords;

uniform Material u_Material;

void main()
{
    FragColor = texture(u_Material.diffuse, TexCoords);
}";
}