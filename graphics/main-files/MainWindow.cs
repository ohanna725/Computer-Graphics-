using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

class MainWindow : GameWindow
{
    const float EarthRadius = 0.20f;
    const float MoonOrbitX = 0.40f, MoonOrbitY = 0.32f;
    const string DefaultTitle = "Asteroid Watch";

    int program, aspectLocation;
    bool loaded = false;
    float time = 0f;                               // real time
    float simTime = 0f;                            // simulation time (stops when paused)
    float speedFactor = 1f;
    float targetZoom = 1f;                         // the camera zoom moves smoothly toward this value
    bool paused = false;
    bool hudDirty = true;                          // true = the information panel must be rebuilt

    Planet? planet;
    Rock? rock;
    Comet comet = new Comet();
    Hud hud = new Hud();
    List<Shape> shapes = new List<Shape>();        // background shapes, in drawing order
    List<Shape> moonParts = new List<Shape>();
    List<Asteroid> asteroids = new List<Asteroid>();
    Asteroid? selected;
    Shape? sunRays;

    const string vertexSource = @"#version 330 core
layout(location = 0) in vec2 aPos;
layout(location = 1) in vec4 aColor;
uniform float uAspect;
uniform vec2 uOffset;
uniform float uAngle;
uniform float uScale;
uniform vec2 uFlip;
uniform float uShear;
out vec4 vColor;
void main()
{
    float c = cos(uAngle);
    float s = sin(uAngle);
    vec2 q = aPos * uFlip;          // Reflection: (-1, 1) mirrors the shape
    q.x += uShear * q.y;            // Shearing: slants the shape
    vec2 p = vec2(q.x * c - q.y * s, q.x * s + q.y * c) * uScale + uOffset;
    gl_Position = vec4(p.x / uAspect, p.y, 0.0, 1.0);
    vColor = aColor;
}";

    const string fragmentSource = @"#version 330 core
in vec4 vColor;
out vec4 FragColor;
void main()
{
    FragColor = vColor;
}";

    public MainWindow(GameWindowSettings g, NativeWindowSettings n) : base(g, n) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.012f, 0.018f, 0.045f, 1.0f);   // very dark navy
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        GL.Viewport(0, 0, ClientSize.X, ClientSize.Y);

        int vs = CompileShader(ShaderType.VertexShader, vertexSource);
        int fs = CompileShader(ShaderType.FragmentShader, fragmentSource);
        program = GL.CreateProgram();
        GL.AttachShader(program, vs);
        GL.AttachShader(program, fs);
        GL.LinkProgram(program);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int ok);
        if (ok == 0) Console.WriteLine(GL.GetProgramInfoLog(program));
        GL.DeleteShader(vs);
        GL.DeleteShader(fs);

        aspectLocation = GL.GetUniformLocation(program, "uAspect");
        Shape.LocOffset = GL.GetUniformLocation(program, "uOffset");
        Shape.LocAngle = GL.GetUniformLocation(program, "uAngle");
        Shape.LocScale = GL.GetUniformLocation(program, "uScale");
        Shape.LocFlip = GL.GetUniformLocation(program, "uFlip");
        Shape.LocShear = GL.GetUniformLocation(program, "uShear");

        planet = new Planet();
        rock = new Rock();
        comet.Build();
        Sounds.Init();
        asteroids = Asteroid.LoadAll("predictions.json");
        Title = DefaultTitle;

        BuildScene();
        loaded = true;
        hudDirty = true;
    }

    // builds all shapes; called again when the window size changes
    // note: ClientSize is the drawing area (Size also counts the title bar and the borders)
    void BuildScene()
    {
        foreach (var old in shapes) old.Dispose();
        foreach (var old in moonParts) old.Dispose();
        shapes.Clear(); moonParts.Clear();
        sunRays = null;

        float ppu = ClientSize.Y / 2f;                 // pixels per world unit
        float aspect = (float)ClientSize.X / ClientSize.Y;

        Shape Add(Shape shape) { shapes.Add(shape); return shape; }
        Shape AddMoon(Shape shape) { moonParts.Add(shape); return shape; }

        Shape Glow(float gx, float gy, float grad, float gr, float gg, float gb, float ga)
        {
            var shape = Shape.Circle(grad, gr, gg, gb, ga, gr, gg, gb, 0f);
            shape.X = gx; shape.Y = gy;
            return Add(shape);
        }

        // 1) nebula clouds in the background (they do not zoom)
        Glow(-aspect * 0.6f, -0.35f, 0.95f, 0.10f, 0.45f, 0.60f, 0.16f).UseZoom = false;
        Glow(-aspect * 0.3f,  0.70f, 0.85f, 0.25f, 0.20f, 0.55f, 0.14f).UseZoom = false;
        Glow( aspect * 0.5f, -0.60f, 0.75f, 0.10f, 0.50f, 0.45f, 0.10f).UseZoom = false;

        // 2) stars (GL_POINTS), they do not zoom either
        var rnd = new Random(7);
        var small = new List<float>();
        var bright = new List<float>();
        for (int i = 0; i < 380; i++)
        {
            float sx0 = (float)(rnd.NextDouble() * 2 - 1) * aspect;
            float sy0 = (float)(rnd.NextDouble() * 2 - 1);
            float br = 0.3f + (float)rnd.NextDouble() * 0.7f;
            float warm = (float)rnd.NextDouble();
            var list = (i % 10 == 0) ? bright : small;
            list.AddRange(new[] { sx0, sy0, br, br * (0.9f + 0.1f * warm), br * (1f - 0.3f * warm), br });
        }
        Add(new Shape(small.ToArray(), PrimitiveType.Points) { PointSize = 2f, UseZoom = false });
        Add(new Shape(bright.ToArray(), PrimitiveType.Points) { PointSize = 3.5f, UseZoom = false });

        // 3) distance rings around the Earth: Midpoint Ellipse algorithm (soft, so the scene stays clean)
        float[,] ring = { { 0.58f, 0.40f }, { 0.80f, 0.56f }, { 1.02f, 0.72f }, { 1.24f, 0.88f } };
        for (int i = 0; i < 4; i++)
        {
            var pts = Raster.MidpointEllipse((int)(ring[i, 0] * ppu), (int)(ring[i, 1] * ppu));
            var halo = Shape.FromPixels(pts, ppu, 0.35f, 0.55f, 0.95f, 0.04f);
            halo.PointSize = 6f;
            Add(halo);
            Add(Shape.FromPixels(pts, ppu, 0.55f, 0.72f, 0.95f, 0.14f));
        }

        // 4) the Moon's orbit
        var moonOrbit = Raster.MidpointEllipse((int)(MoonOrbitX * ppu), (int)(MoonOrbitY * ppu));
        Add(Shape.FromPixels(moonOrbit, ppu, 0.70f, 0.75f, 0.85f, 0.25f));

        // 5) the Sun, far away in the top right corner (it does not zoom)
        float sunX = aspect * 0.80f, sunY = 0.74f;
        Glow(sunX, sunY, 0.30f, 1f, 0.70f, 0.30f, 0.22f).UseZoom = false;
        Glow(sunX, sunY, 0.18f, 1f, 0.80f, 0.40f, 0.45f).UseZoom = false;

        var rays = new List<(int x, int y)>();
        for (int i = 0; i < 16; i++)
        {
            double ang = 2 * Math.PI * i / 16;
            int x0 = (int)(0.09f * ppu * Math.Cos(ang)), y0 = (int)(0.09f * ppu * Math.Sin(ang));
            int x1 = (int)(0.15f * ppu * Math.Cos(ang)), y1 = (int)(0.15f * ppu * Math.Sin(ang));
            rays.AddRange(Raster.BresenhamLine(x0, y0, x1, y1));
        }
        sunRays = Shape.FromPixels(rays, ppu, 1f, 0.82f, 0.40f, 0.80f);
        sunRays.X = sunX; sunRays.Y = sunY;
        sunRays.UseZoom = false;
        Add(sunRays);

        var core = Shape.Circle(0.07f, 1f, 0.97f, 0.70f, 1f, 1f, 0.65f, 0.20f, 1f);
        core.X = sunX; core.Y = sunY;
        core.UseZoom = false;
        Add(core);

        // 6) atmosphere glow behind the Earth
        Glow(0f, 0f, 0.31f, 0.30f, 0.65f, 1f, 0.35f);

        // 7) the Moon
        AddMoon(Shape.Circle(0.035f, 0.93f, 0.93f, 0.95f, 1f, 0.55f, 0.56f, 0.62f, 1f));
        AddMoon(Shape.Circle(0.009f, 0.45f, 0.46f, 0.52f, 0.8f, 0.45f, 0.46f, 0.52f, 0.8f, 16, -0.012f, 0.008f));
        AddMoon(Shape.Circle(0.006f, 0.45f, 0.46f, 0.52f, 0.8f, 0.45f, 0.46f, 0.52f, 0.8f, 16, 0.014f, -0.010f));

        // 8) the asteroids
        foreach (var a in asteroids) a.Build(ppu);
    }

    int CompileShader(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) Console.WriteLine(GL.GetShaderInfoLog(shader));
        return shader;
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        if (ClientSize.X == 0 || ClientSize.Y == 0) return;      // the window is minimized
        GL.Viewport(0, 0, ClientSize.X, ClientSize.Y);
        if (loaded) BuildScene();
        hudDirty = true;
    }

    // converts the mouse position (pixels) to scene coordinates and finds the asteroid under it
    // (the position is divided by the zoom, to get back to the coordinates of the scene)
    Asteroid? FindAsteroidAt(Vector2 mouse)
    {
        if (ClientSize.X == 0 || ClientSize.Y == 0) return null;
        float aspect = (float)ClientSize.X / ClientSize.Y;
        float wx = (mouse.X / ClientSize.X * 2f - 1f) * aspect / Shape.Zoom;
        float wy = (1f - mouse.Y / ClientSize.Y * 2f) / Shape.Zoom;

        Asteroid? best = null;
        float bestDist = float.MaxValue;
        foreach (var a in asteroids)
        {
            float dx = a.X - wx, dy = a.Y - wy;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            if (dist < a.PickRadius && dist < bestDist) { best = a; bestDist = dist; }
        }
        return best;
    }

    // mouse move: the asteroid under the mouse gets a ring and its orbit appears
    protected override void OnMouseMove(MouseMoveEventArgs e)
    {
        base.OnMouseMove(e);
        var under = FindAsteroidAt(MousePosition);
        foreach (var a in asteroids) a.Hovered = (a == under);
    }

    // mouse click: select an asteroid to see the prediction of the model
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButton.Left) return;

        var best = FindAsteroidAt(MousePosition);

        // release the previous asteroid
        foreach (var a in asteroids) { a.Selected = false; a.Frozen = false; }
        selected = best;
        hudDirty = true;                 // the information panel must show the new asteroid

        if (best == null) return;

        best.Selected = true;
        best.Frozen = true;              // it stops, so you can read its data
        best.Revealed = true;

        if (best.Data.Hazardous) Sounds.PlayHazard(); else Sounds.PlaySafe();
    }

    // mouse wheel: zoom in and out around the Earth
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        targetZoom = Math.Clamp(targetZoom * MathF.Pow(1.18f, e.OffsetY), 0.6f, 3.5f);
    }

    // keyboard: Space = pause, Up/Down = speed, R = reset, Esc = exit
    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Keys.Space) { paused = !paused; hudDirty = true; }
        else if (e.Key == Keys.Up) { speedFactor = MathF.Min(4f, speedFactor * 1.5f); hudDirty = true; }
        else if (e.Key == Keys.Down) { speedFactor = MathF.Max(0.1f, speedFactor / 1.5f); hudDirty = true; }
        else if (e.Key == Keys.R)
        {
            foreach (var a in asteroids) { a.Revealed = false; a.Selected = false; a.Frozen = false; }
            selected = null;
            targetZoom = 1f;
            hudDirty = true;
        }
        else if (e.Key == Keys.Escape) Close();
    }

    // runs every frame: e.Time is the time since the last frame (delta time)
    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        float dt = (float)e.Time;
        float simDt = paused ? 0f : dt * speedFactor;
        time += dt;
        simTime += simDt;

        // smooth zoom: it moves a part of the way toward the target in every frame
        Shape.Zoom += (targetZoom - Shape.Zoom) * MathF.Min(1f, dt * 8f);

        if (sunRays != null) sunRays.Angle = simTime * 0.05f;

        float mx = MoonOrbitX * MathF.Cos(simTime * 0.45f);
        float my = MoonOrbitY * MathF.Sin(simTime * 0.45f);
        foreach (var s in moonParts) { s.X = mx; s.Y = my; s.Angle = simTime * 0.2f; }

        if (ClientSize.Y > 0) comet.Update(simDt, (float)ClientSize.X / ClientSize.Y);

        foreach (var a in asteroids) a.Update(time, dt, simDt);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        if (ClientSize.X == 0 || ClientSize.Y == 0) return;      // the window is minimized

        GL.Clear(ClearBufferMask.ColorBufferBit);

        float aspect = (float)ClientSize.X / ClientSize.Y;
        float zoom = Shape.Zoom;

        GL.UseProgram(program);
        GL.Uniform1(aspectLocation, aspect);
        foreach (var s in shapes) s.Draw();

        // the comet flies in the sky, so it does not zoom
        Shape.Zoom = 1f;
        comet.Draw();
        Shape.Zoom = zoom;

        foreach (var a in asteroids) a.DrawTrail();

        // when the Moon is in the upper half of its orbit it is behind the Earth
        bool moonBehind = moonParts.Count > 0 && moonParts[0].Y > 0f;
        if (moonBehind) foreach (var s in moonParts) s.Draw();

        planet?.Draw(aspect, 0f, 0f, EarthRadius * zoom, simTime);

        GL.UseProgram(program);
        GL.Uniform1(aspectLocation, aspect);
        if (!moonBehind) foreach (var s in moonParts) s.Draw();

        // asteroids: glow, then the rocks (own shader), then brackets and hover ring
        foreach (var a in asteroids) a.DrawGlow();
        if (rock != null) foreach (var a in asteroids) a.DrawRock(rock, aspect);

        GL.UseProgram(program);
        GL.Uniform1(aspectLocation, aspect);
        foreach (var a in asteroids) a.DrawBrackets();
        foreach (var a in asteroids) a.DrawHoverRing();

        // the information panel is drawn last, on top of everything (it does not zoom)
        if (hudDirty)
        {
            hud.Rebuild(ClientSize.X, ClientSize.Y, selected, asteroids.Count, paused, speedFactor);
            hudDirty = false;
        }
        Shape.Zoom = 1f;
        hud.Draw();
        Shape.Zoom = zoom;

        SwapBuffers();
    }
}