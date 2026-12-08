
#version 330 core

layout (location = 0) in vec2 aPosition;
layout (location = 1) in float aSize;
layout (location = 2) in vec3 aColor;

uniform float uAspectRatio;

out vec3 vColor;

void main()
{
    vec2 position = aPosition;

    position.x /= uAspectRatio;

    gl_Position = vec4(position, 0.0, 1.0);
    gl_PointSize = aSize;

    vColor = aColor;
}
