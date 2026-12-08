#version 330 core

layout (location = 0) in vec2 aPosition;
layout (location = 1) in float aSize;
layout (location = 2) in float aBrightness;

out float vBrightness;

void main()
{
    gl_Position = vec4(aPosition, 0.0, 1.0);
    gl_PointSize = aSize;

    vBrightness = aBrightness;
}