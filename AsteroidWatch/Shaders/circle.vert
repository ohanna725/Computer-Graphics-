
#version 330 core

layout (location = 0) in vec2 aPosition;

uniform vec2 uCenter;
uniform float uRadius;
uniform float uAspectRatio;

void main()
{
    vec2 position = aPosition * uRadius + uCenter;

    position.x /= uAspectRatio;

    gl_Position = vec4(position, 0.0, 1.0);
}
