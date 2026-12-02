#version 330 core

// Varianta A: scena de noapte
// Iluminare Blinn-Phong pe fragment

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;

uniform vec3 uViewPos;

// Lumina ambientala
uniform vec3 uAmbient;

// Luna - lumina directionala
uniform vec3 uMoonDir;
uniform vec3 uMoonColor;
uniform float uMoonStrength;

// Felinare - lumini punctiforme
#define LAMPS 4

uniform vec3 uLampPos[LAMPS];
uniform float uLampPower[LAMPS];
uniform vec3 uLampColor;

// Lanterna - lumina spot
uniform vec3 uSpotPos;
uniform vec3 uSpotDir;
uniform float uSpotPower;
uniform float uSpotAngle;

// Proprietatile materialului
uniform float uKs;
uniform float uShininess;

// BONUS: emisia proprie a ferestrelor
uniform vec3 uEmission;

out vec4 FragColor;

// Componenta difuza si speculara Blinn-Phong
vec3 shade(vec3 N, vec3 V, vec3 L, vec3 light)
{
    float diffuse = max(dot(N, L), 0.0);
    float specular = 0.0;

    if (diffuse > 0.0)
    {
        vec3 H = normalize(L + V);

        specular = pow(
            max(dot(N, H), 0.0),
            4.0 * uShininess);
    }

    return (diffuse * vBase + uKs * specular) * light;
}

// Atenuarea luminii cu distanta
float attenuation(float d)
{
    return 1.0 / (1.0 + 0.22 * d + 0.2 * d * d);
}

void main()
{
    vec3 N = normalize(vNormal);
    vec3 V = normalize(uViewPos - vWorldPos);

    // Componenta ambientala
    vec3 color = uAmbient * vBase;

    // Luna - lumina directionala
    color += shade(
        N, V,
        normalize(-uMoonDir),
        uMoonColor * uMoonStrength);

    // Cele patru felinare
    for (int i = 0; i < LAMPS; i++)
    {
        vec3 toLight = uLampPos[i] - vWorldPos;

        float d = max(length(toLight), 0.0001);

        color += shade(
            N, V,
            toLight / d,
            uLampColor * uLampPower[i] *
            1.3 * attenuation(d));
    }

    // Lanterna atasata camerei
    vec3 toSpot = uSpotPos - vWorldPos;

    float ds = max(length(toSpot), 0.0001);

    vec3 Ls = toSpot / ds;

    float cosTheta = dot(-Ls, normalize(uSpotDir));

    float outer = cos(radians(uSpotAngle));
    float inner = cos(radians(uSpotAngle * 0.75));

    // Marginea neteda a conului
    float cone = smoothstep(outer, inner, cosTheta);

    color += shade(
        N, V, Ls,
        vec3(1.0, 0.97, 0.9) *
        uSpotPower * cone * 3.0 /
        (1.0 + 0.02 * ds * ds));

    // BONUS: adaugam lumina proprie a materialului
    color += uEmission;

    FragColor = vec4(color, 1.0);
}