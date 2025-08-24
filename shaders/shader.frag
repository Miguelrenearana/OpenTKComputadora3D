#version 330 core
out vec4 FragColor;

in vec3 vNormal;
in vec3 vFragPos;

uniform vec3 baseColor;

// Luz direccional simple
const vec3 lightDir = normalize(vec3(-0.3, -0.8, -0.5));
const float ambientStrength = 0.25;

void main()
{
    float diff = max(dot(normalize(vNormal), -lightDir), 0.0);
    vec3 ambient = ambientStrength * baseColor;
    vec3 diffuse = diff * baseColor;

    vec3 color = ambient + diffuse;
    FragColor = vec4(color, 1.0);
}