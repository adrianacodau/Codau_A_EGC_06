#version 330 core

// Varianta A: Ceas analogic procedural
// Bonus: cifre romane desenate din segmente

in vec3 vColor;
in vec2 vUV;

uniform bool uShowUV;
uniform float uTime;

// Unghiurile acelor
uniform float uHourAngle;
uniform float uMinuteAngle;
uniform float uSecondAngle;

// Parametri reglabili
uniform float uRimWidth;
uniform float uTickWidth;

// Tema si culorile
uniform float uTheme;
uniform vec3 uFaceDay;
uniform vec3 uFaceNight;
uniform vec3 uRimColor;
uniform vec3 uAccentColor;

out vec4 FragColor;

const float PI = 3.14159265;
const float TAU = 6.2831853;


// Distanta dintre un punct si un segment
float segmentDistance(vec2 p, vec2 a, vec2 b)
{
    vec2 pa = p - a;
    vec2 ba = b - a;

    float h = clamp(
        dot(pa, ba) / dot(ba, ba), 0.0, 1.0
    );

    return length(pa - ba * h);
}


// Segment cu margini netede
float stroke(vec2 p, vec2 a, vec2 b, float w)
{
    float d = segmentDistance(p, a, b);
    float aa = max(fwidth(d), 0.0005);

    return 1.0 - smoothstep(w - aa, w + aa, d);
}


// Cerc cu margine neteda
float circleMask(vec2 p, float radius)
{
    float d = length(p);
    float aa = max(fwidth(d), 0.0005);

    return 1.0 - smoothstep(
        radius - aa, radius + aa, d
    );
}


// Litera romana I
float romanI(vec2 p)
{
    float m = stroke(
        p, vec2(0.0, -0.5),
        vec2(0.0, 0.5), 0.055
    );

    m = max(m, stroke(
        p, vec2(-0.15, 0.5),
        vec2(0.15, 0.5), 0.045
    ));

    m = max(m, stroke(
        p, vec2(-0.15, -0.5),
        vec2(0.15, -0.5), 0.045
    ));

    return m;
}


// Litera romana V
float romanV(vec2 p)
{
    float a = stroke(
        p, vec2(-0.23, 0.5),
        vec2(0.0, -0.5), 0.055
    );

    float b = stroke(
        p, vec2(0.0, -0.5),
        vec2(0.23, 0.5), 0.055
    );

    return max(a, b);
}


// Litera romana X
float romanX(vec2 p)
{
    float a = stroke(
        p, vec2(-0.23, -0.5),
        vec2(0.23, 0.5), 0.055
    );

    float b = stroke(
        p, vec2(-0.23, 0.5),
        vec2(0.23, -0.5), 0.055
    );

    return max(a, b);
}


// Deseneaza o litera: 0 = I, 1 = V, 2 = X
float romanLetter(vec2 p, int letter)
{
    if (letter == 0)
        return romanI(p);

    if (letter == 1)
        return romanV(p);

    return romanX(p);
}


// Construieste numerele romane de la I la XII
float romanNumber(vec2 p, int n)
{
    ivec4 letters = ivec4(0);
    int count = 1;

    if (n == 1)
    {
        letters = ivec4(0, 0, 0, 0);
        count = 1;
    }
    else if (n == 2)
    {
        letters = ivec4(0, 0, 0, 0);
        count = 2;
    }
    else if (n == 3)
    {
        letters = ivec4(0, 0, 0, 0);
        count = 3;
    }
    else if (n == 4)
    {
        letters = ivec4(0, 1, 0, 0);
        count = 2;
    }
    else if (n == 5)
    {
        letters = ivec4(1, 0, 0, 0);
        count = 1;
    }
    else if (n == 6)
    {
        letters = ivec4(1, 0, 0, 0);
        count = 2;
    }
    else if (n == 7)
    {
        letters = ivec4(1, 0, 0, 0);
        count = 3;
    }
    else if (n == 8)
    {
        letters = ivec4(1, 0, 0, 0);
        count = 4;
    }
    else if (n == 9)
    {
        letters = ivec4(0, 2, 0, 0);
        count = 2;
    }
    else if (n == 10)
    {
        letters = ivec4(2, 0, 0, 0);
        count = 1;
    }
    else if (n == 11)
    {
        letters = ivec4(2, 0, 0, 0);
        count = 2;
    }
    else if (n == 12)
    {
        letters = ivec4(2, 0, 0, 0);
        count = 3;
    }

    float m = 0.0;

    // Centram literele fiecarui numar
    for (int j = 0; j < count; j++)
    {
        float offset =
            (float(j) - float(count - 1) * 0.5) * 0.58;

        vec2 q = p - vec2(offset, 0.0);

        m = max(m, romanLetter(q, letters[j]));
    }

    return m;
}


// Directia unui ac, masurata de la ora 12
vec2 handDirection(float angle)
{
    return vec2(sin(angle), cos(angle));
}


void main()
{
    // Afisarea coordonatelor UV cu tasta U
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    // Originea in centrul cadranului
    vec2 p = vUV - vec2(0.5);
    float r = length(p);

    float radius = 0.48;
    float faceRadius = radius - uRimWidth;

    // Transparenta in exteriorul ceasului
    float alpha = circleMask(p, radius);

    if (alpha <= 0.0)
    {
        FragColor = vec4(0.0);
        return;
    }

    // Culorile temei de zi si de noapte
    vec3 faceColor = mix(
        uFaceDay, uFaceNight, uTheme
    );

    vec3 inkColor = mix(
        vec3(0.08, 0.07, 0.06),
        vec3(0.95, 0.86, 0.62),
        uTheme
    );

    // Rama aurie, cu efect metalic discret
    float angle = atan(p.x, p.y);

    float shine = 0.80 + 0.20 *
        cos(angle * 2.0 - uTime * 0.15);

    vec3 rim = uRimColor * shine;

    vec3 color = rim;

    // Conturul interior al ramei
    float inner = circleMask(p, faceRadius + 0.008);

    color = mix(
        color, vec3(0.09, 0.08, 0.07), inner
    );

    // Cadranul
    float face = circleMask(p, faceRadius);

    color = mix(color, faceColor, face);


    // ----------------------------------
    // 60 de gradatii
    // ----------------------------------

    float ticks = 0.0;

    for (int i = 0; i < 60; i++)
    {
        float a = float(i) * TAU / 60.0;

        vec2 dir = vec2(sin(a), cos(a));

        bool major = (i % 5 == 0);

        float outer = faceRadius - 0.012;

        float tickLength = major ? 0.045 : 0.022;

        float width = major ?
            uTickWidth * 1.5 : uTickWidth * 0.65;

        vec2 start = dir * (outer - tickLength);
        vec2 end = dir * outer;

        ticks = max(
            ticks, stroke(p, start, end, width)
        );
    }

    color = mix(color, inkColor, ticks);


    // ----------------------------------
    // Bonus: cifrele romane
    // ----------------------------------

    float numbers = 0.0;

    float numberRadius = faceRadius - 0.105;

    for (int i = 1; i <= 12; i++)
    {
        float a = float(i) * TAU / 12.0;

        vec2 position =
            vec2(sin(a), cos(a)) * numberRadius;

        // Coordonate locale ale numarului
        vec2 q = (p - position) / 0.052;

        numbers = max(
            numbers, romanNumber(q, i)
        );
    }

    color = mix(color, inkColor, numbers);


    // ----------------------------------
    // Acul orar
    // ----------------------------------

    vec2 hourDir = handDirection(uHourAngle);

    float hourHand = stroke(
        p,
        -hourDir * 0.035,
        hourDir * 0.19,
        0.012
    );

    color = mix(color, inkColor, hourHand);


    // ----------------------------------
    // Acul minutar
    // ----------------------------------

    vec2 minuteDir = handDirection(uMinuteAngle);

    float minuteHand = stroke(
        p,
        -minuteDir * 0.035,
        minuteDir * 0.275,
        0.008
    );

    color = mix(color, inkColor, minuteHand);


    // ----------------------------------
    // Acul secundar
    // ----------------------------------

    vec2 secondDir = handDirection(uSecondAngle);

    float secondHand = stroke(
        p,
        -secondDir * 0.065,
        secondDir * 0.335,
        0.003
    );

    color = mix(color, uAccentColor, secondHand);


    // Centrul ceasului
    color = mix(
        color, inkColor, circleMask(p, 0.018)
    );

    color = mix(
        color, uAccentColor, circleMask(p, 0.011)
    );

    FragColor = vec4(color * vColor, alpha);
}