using OpenTK.Graphics.OpenGL4;

// draws one rocky asteroid with a fragment shader: irregular outline, craters and lighting
class Rock
{
    int program, vao, vbo;
    int locAspect, locOffset, locScale, locAngle, locSeed, locTint, locReveal;

    const string vertexSource = @"#version 330 core
layout(location = 0) in vec2 aPos;
uniform float uAspect;
uniform vec2 uOffset;
uniform float uScale;
uniform float uAngle;
out vec2 vUV;      // fixed to the screen (used for the light)
out vec2 vLocal;   // turns with the rock (used for the shape and the craters)
void main()
{
    vUV = aPos;
    float c = cos(uAngle);
    float s = sin(uAngle);
    vLocal = vec2(aPos.x * c + aPos.y * s, -aPos.x * s + aPos.y * c);
    vec2 p = aPos * uScale + uOffset;
    gl_Position = vec4(p.x / uAspect, p.y, 0.0, 1.0);
}";

    const string fragmentSource = @"#version 330 core
in vec2 vUV;
in vec2 vLocal;
uniform float uSeed;
uniform vec3 uTint;
uniform float uReveal;
out vec4 FragColor;

float hash(vec3 p)
{
    p = fract(p * 0.3183099 + 0.1);
    p *= 17.0;
    return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float noise(vec3 x)
{
    vec3 i = floor(x);
    vec3 f = fract(x);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash(i + vec3(0,0,0)), hash(i + vec3(1,0,0)), f.x),
                   mix(hash(i + vec3(0,1,0)), hash(i + vec3(1,1,0)), f.x), f.y),
               mix(mix(hash(i + vec3(0,0,1)), hash(i + vec3(1,0,1)), f.x),
                   mix(hash(i + vec3(0,1,1)), hash(i + vec3(1,1,1)), f.x), f.y), f.z);
}

float fbm(vec3 p)
{
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++)
    {
        v += a * noise(p);
        p = p * 2.1 + vec3(1.7, 9.2, 3.1);
        a *= 0.5;
    }
    return v;
}

void main()
{
    float r = length(vLocal);
    float ang = atan(vLocal.y, vLocal.x);

    // irregular outline: the radius changes with the angle
    float edge = 0.70 + 0.24 * fbm(vec3(cos(ang) * 1.5, sin(ang) * 1.5, uSeed));
    if (r > edge + 0.03) discard;
    float alpha = 1.0 - smoothstep(edge - 0.03, edge + 0.03, r);

    // rough surface and craters
    float h = fbm(vec3(vLocal * 3.2, uSeed * 1.7));
    float c1 = noise(vec3(vLocal * 5.0, uSeed + 3.0));
    float c2 = noise(vec3((vLocal + vec2(0.06, 0.06)) * 5.0, uSeed + 3.0));
    float crater = smoothstep(0.66, 0.78, c1);
    float rim = clamp((c2 - c1) * 6.0, 0.0, 1.0) * crater;

    // a rounded shape plus little bumps from the surface height
    vec2 p = vUV / max(edge, 0.3);
    float z = sqrt(max(1.0 - dot(p, p), 0.0));
    vec2 grad = vec2(dFdx(h), dFdy(h));
    vec3 n = normalize(vec3(p, z + 0.15) - vec3(grad * 25.0, 0.0));

    // light from the Sun (top right)
    vec3 L = normalize(vec3(0.65, 0.65, 0.55));
    float diff = clamp(dot(n, L), 0.0, 1.0);

    // gray rock before the click, colored rock after it
    vec3 gray = vec3(0.50, 0.48, 0.46) * (0.7 + 0.6 * h);
    vec3 colored = uTint * (0.75 + 0.5 * h);
    vec3 baseColor = mix(gray, colored, uReveal);
    baseColor *= 1.0 - 0.5 * crater;
    baseColor += 0.12 * rim;

    vec3 col = baseColor * (0.20 + 1.0 * diff);
    float fres = pow(1.0 - clamp(n.z, 0.0, 1.0), 2.0);
    col += uTint * fres * 0.9 * uReveal;

    FragColor = vec4(col, alpha);
}";

    public Rock()
    {
        int vs = Compile(ShaderType.VertexShader, vertexSource);
        int fs = Compile(ShaderType.FragmentShader, fragmentSource);
        program = GL.CreateProgram();
        GL.AttachShader(program, vs);
        GL.AttachShader(program, fs);
        GL.LinkProgram(program);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int ok);
        if (ok == 0) Console.WriteLine(GL.GetProgramInfoLog(program));
        GL.DeleteShader(vs);
        GL.DeleteShader(fs);

        locAspect = GL.GetUniformLocation(program, "uAspect");
        locOffset = GL.GetUniformLocation(program, "uOffset");
        locScale = GL.GetUniformLocation(program, "uScale");
        locAngle = GL.GetUniformLocation(program, "uAngle");
        locSeed = GL.GetUniformLocation(program, "uSeed");
        locTint = GL.GetUniformLocation(program, "uTint");
        locReveal = GL.GetUniformLocation(program, "uReveal");

        float[] quad = { -1f, -1f, 1f, -1f, 1f, 1f, -1f, 1f };
        vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);
        vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, quad.Length * sizeof(float), quad, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
    }

    int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) Console.WriteLine(GL.GetShaderInfoLog(shader));
        return shader;
    }

    public void Draw(float aspect, float x, float y, float scale, float angle, float seed,
                     float tr, float tg, float tb, float reveal)
    {
        GL.UseProgram(program);
        GL.Uniform1(locAspect, aspect);
        GL.Uniform2(locOffset, x, y);
        GL.Uniform1(locScale, scale);
        GL.Uniform1(locAngle, angle);
        GL.Uniform1(locSeed, seed);
        GL.Uniform3(locTint, tr, tg, tb);
        GL.Uniform1(locReveal, reveal);
        GL.BindVertexArray(vao);
        GL.DrawArrays(PrimitiveType.TriangleFan, 0, 4);
    }
}