using OpenTK.Graphics.OpenGL4;

// draws a detailed Earth with a fragment shader (procedural: no image files needed)
class Planet
{
    int program, vao, vbo;
    int locAspect, locOffset, locScale, locTime, locLight;

    const string vertexSource = @"#version 330 core
layout(location = 0) in vec2 aPos;
uniform float uAspect;
uniform vec2 uOffset;
uniform float uScale;
out vec2 vUV;
void main()
{
    vUV = aPos;
    vec2 p = aPos * uScale + uOffset;
    gl_Position = vec4(p.x / uAspect, p.y, 0.0, 1.0);
}";

    const string fragmentSource = @"#version 330 core
in vec2 vUV;
uniform float uTime;
uniform vec3 uLight;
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
    for (int i = 0; i < 5; i++)
    {
        v += a * noise(p);
        p = p * 2.03 + vec3(1.7, 9.2, 3.1);
        a *= 0.5;
    }
    return v;
}

vec3 spinY(vec3 v, float a)
{
    float c = cos(a);
    float s = sin(a);
    return vec3(c * v.x + s * v.z, v.y, -s * v.x + c * v.z);
}

void main()
{
    float r = length(vUV);
    if (r > 1.0) discard;

    // a point on a sphere that faces the camera
    vec3 n = vec3(vUV, sqrt(1.0 - r * r));

    // planet coordinates: tilted axis (23.5 degrees), then spin
    float t = 0.41;
    vec3 b = vec3(n.x * cos(t) + n.y * sin(t), -n.x * sin(t) + n.y * cos(t), n.z);
    vec3 q = spinY(b, uTime * 0.15);

    // sea and land
    float h = fbm(q * 2.2 + 3.0);
    float landMask = smoothstep(0.50, 0.53, h);

    vec3 ocean = mix(vec3(0.01, 0.06, 0.25), vec3(0.05, 0.38, 0.62), smoothstep(0.28, 0.50, h));

    float dry = smoothstep(0.42, 0.62, fbm(q * 3.0 + 7.0));
    vec3 land = mix(vec3(0.10, 0.38, 0.12), vec3(0.62, 0.50, 0.30), dry);
    land = mix(land, vec3(0.45, 0.42, 0.38), smoothstep(0.56, 0.72, h) * 0.7);

    // ice at the poles
    float lat = abs(b.y) + 0.08 * fbm(q * 6.0);
    float ice = smoothstep(0.82, 0.90, lat);

    vec3 surface = mix(ocean, land, landMask);
    surface = mix(surface, vec3(0.92, 0.95, 1.0), ice);

    // clouds move at a different speed
    vec3 cq = spinY(b, uTime * 0.20);
    float cloud = smoothstep(0.50, 0.75, fbm(cq * 3.5 + 11.0)) * 0.9;

    // light from the Sun
    vec3 L = normalize(uLight);
    float ndl = dot(n, L);
    float day = smoothstep(-0.10, 0.30, ndl);
    float diff = clamp(ndl, 0.0, 1.0);

    vec3 lit = surface * (0.06 + 1.05 * diff);

    // sun reflection on the sea
    vec3 refl = reflect(-L, n);
    float spec = pow(max(refl.z, 0.0), 40.0) * (1.0 - landMask) * (1.0 - ice) * 0.7;
    lit += vec3(1.0, 0.95, 0.85) * spec * day;

    // city lights on the night side
    float city = smoothstep(0.80, 0.92, noise(q * 70.0)) * landMask * (1.0 - ice) * (1.0 - day);
    lit += vec3(1.0, 0.75, 0.35) * city * 0.9;

    vec3 cloudColor = vec3(1.0) * (0.10 + 0.95 * diff);
    vec3 col = mix(lit, cloudColor, cloud);

    // blue atmosphere at the edge
    float fres = pow(1.0 - n.z, 2.5);
    col += vec3(0.25, 0.55, 1.0) * fres * (0.35 + 0.8 * clamp(ndl + 0.4, 0.0, 1.0));

    // warm tint where day meets night
    float term = smoothstep(0.0, 0.2, ndl) * (1.0 - smoothstep(0.2, 0.5, ndl));
    col += vec3(0.9, 0.45, 0.2) * term * 0.08;

    float alpha = 1.0 - smoothstep(0.985, 1.0, r);
    FragColor = vec4(col, alpha);
}";

    public Planet()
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
        locTime = GL.GetUniformLocation(program, "uTime");
        locLight = GL.GetUniformLocation(program, "uLight");

        // a square that covers the planet; the shader draws the sphere inside it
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

    public void Draw(float aspect, float x, float y, float radius, float time)
    {
        GL.UseProgram(program);
        GL.Uniform1(locAspect, aspect);
        GL.Uniform2(locOffset, x, y);
        GL.Uniform1(locScale, radius);
        GL.Uniform1(locTime, time);
        GL.Uniform3(locLight, 0.75f, 0.60f, 0.55f);   // direction toward the Sun
        GL.BindVertexArray(vao);
        GL.DrawArrays(PrimitiveType.TriangleFan, 0, 4);
    }
}