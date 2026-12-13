using AxisEngine.Core.Graphics.Assets;
using AxisEngine.Core.Graphics.Enums;
using AxisEngine.Core.Resources;
using AxisEngine.Mathematics;
using AxisEngine.OpenGLBackend.RendersSystem;
using AxisEngine.OpenGLBackend.Resources.Creators;

namespace AxisEngine.OpenGLBackend.Resources;

public static class Phong
{
    public static OpenGLMaterial CreateMaterial(IResourceManager resources)
    {
        using var asset = new ShaderAsset("Phong", "", new ShaderAssetData(Vertex, Fragment));
        var shader = (OpenGLShader)new OpenGLShaderCreator().Create(asset, resources);
        resources.RegisterResource(shader.Id, shader);
        var material = new OpenGLMaterial();
        material.SetShader(RenderPass.Forward, shader);
        material.SetUniform("uAlbedo", Vector3.One);
        material.SetUniform("uAmbient", new Vector3(0.06f));
        material.SetUniform("uViewPosition", new Vector3(0, 0, 2));
        material.SetUniform("uSpecular", 0.3f);
        material.SetUniform("uShininess", 32f);
        resources.RegisterResource(material.Id, material);
        return material;
    }

    private const string Vertex = """
        #version 330 core
        layout(location = 0) in vec3 position;
        layout(location = 1) in vec3 normal;
        uniform mat4 uModel;
        uniform mat4 uViewProjection;
        out vec3 worldPosition;
        out vec3 worldNormal;
        void main() {
            vec4 world = uModel * vec4(position, 1.0);
            worldPosition = world.xyz;
            worldNormal = transpose(inverse(mat3(uModel))) * normal;
            gl_Position = uViewProjection * world;
        }
        """;

    private static readonly string Fragment = $$"""
        #version 330 core
        struct Light {
            int kind;
            vec3 color;
            vec3 direction;
            vec3 position;
            float range;
            vec2 cone;
        };
        uniform Light uLights[{{OpenGLLightRenderSystem.MaxLights}}];
        uniform int uLightCount;
        uniform vec3 uAlbedo, uAmbient, uViewPosition;
        uniform float uSpecular, uShininess;
        in vec3 worldPosition;
        in vec3 worldNormal;
        out vec4 color;

        vec3 unitVector(vec3 v) {
            return v / max(length(v), 0.00001);
        }

        void main() {
            vec3 N = unitVector(worldNormal);
            vec3 V = unitVector(uViewPosition - worldPosition);
            vec3 result = uAlbedo * uAmbient;
            for (int i = 0; i < uLightCount; ++i) {
                Light light = uLights[i];
                vec3 L;
                float attenuation = 1.0;
                if (light.kind == 0) {
                    L = unitVector(-light.direction);
                } else {
                    vec3 delta = light.position - worldPosition;
                    float distanceToLight = length(delta);
                    if (distanceToLight >= light.range) continue;
                    L = unitVector(delta);
                    float falloff = 1.0 - distanceToLight / light.range;
                    attenuation = falloff * falloff;
                    if (light.kind == 2) {
                        float angle = dot(-L, unitVector(light.direction));
                        attenuation *= smoothstep(light.cone.x, light.cone.y, angle);
                    }
                }
                float diffuse = max(dot(N, L), 0.0);
                if (diffuse <= 0.0) continue;
                float specular = pow(max(dot(reflect(-L, N), V), 0.0), max(1.0, uShininess));
                result += (diffuse * uAlbedo + specular * uSpecular) * light.color * attenuation;
            }
            color = vec4(result, 1.0);
        }
        """;
}
