#version 330 core

// Iluminarea Phong si Blinn-Phong

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;

uniform vec3 uLightPos;
uniform vec3 uLightColor;
uniform vec3 uViewPos;
uniform vec3 uAttenuation;
uniform bool uBlinn;

uniform float uKa;
uniform float uKd;
uniform float uKs;
uniform float uShininess;

out vec4 FragColor;

void main()
{
    // TODO 8.4: modelul Phong pe fragment
    vec3 N = normalize(vNormal);
    vec3 L = normalize(uLightPos - vWorldPos);
    vec3 V = normalize(uViewPos - vWorldPos);

    // Componenta ambientala
    vec3 ambient = uKa * vBase;

    // Componenta difuza
    float diffuse = max(dot(N, L), 0.0);

    // Componenta speculara
    float specular = 0.0;

    if (diffuse > 0.0)
    {
        // TODO 8.6 (a): Blinn-Phong
        if (uBlinn)
        {
            vec3 H = normalize(L + V);
            specular = pow(max(dot(N, H), 0.0),
                           4.0 * uShininess);
        }
        else
        {
            vec3 R = reflect(-L, N);
            specular = pow(max(dot(R, V), 0.0),
                           uShininess);
        }
    }

    // TODO 8.6 (b): atenuarea luminii
    float d = length(uLightPos - vWorldPos);

    float attenuation = 1.0 / (uAttenuation.x +
                               uAttenuation.y * d +
                               uAttenuation.z * d * d);

    // Combinam cele trei componente
    vec3 color = ambient + attenuation *
        (uKd * diffuse * vBase * uLightColor +
         uKs * specular * uLightColor);

    FragColor = vec4(color, 1.0);
}