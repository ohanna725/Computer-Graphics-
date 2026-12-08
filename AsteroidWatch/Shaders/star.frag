#version 330 core

in float vBrightness;

out vec4 FragColor;

void main()
{
    vec2 coord = gl_PointCoord - vec2(0.5);

    float distanceFromCenter = length(coord);

    if (distanceFromCenter > 0.5)
        discard;

    FragColor = vec4(
        vec3(vBrightness),
        1.0
    );
}