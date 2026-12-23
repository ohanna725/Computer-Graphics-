using OpenTK.Graphics.OpenGL4;

// one drawable shape: vertices are (x, y, r, g, b, a)
// every shape has its own position (X, Y), rotation (Angle), size (Scale),
// reflection (FlipX, FlipY) and shear (Shear)
class Shape
{
    // uniform locations, set once by MainWindow after the shader is linked
    public static int LocOffset, LocAngle, LocScale, LocFlip, LocShear;

    // camera zoom: everything that uses it is moved and scaled around the Earth (the center)
    public static float Zoom = 1f;
    public bool UseZoom = true;               // false for the background (stars, nebula, Sun)

    int vao, vbo, count;
    PrimitiveType type;
    public float PointSize = 2f;
    public float X, Y, Angle, Scale = 1f;
    public float FlipX = 1f, FlipY = 1f;      // -1 means a reflection (mirror)
    public float Shear = 0f;

    public Shape(float[] vertices, PrimitiveType type)
    {
        this.type = type;
        count = vertices.Length / 6;

        vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);
        vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 6 * sizeof(float), 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    public void Draw()
    {
        float z = UseZoom ? Zoom : 1f;
        GL.Uniform2(LocOffset, X * z, Y * z);     // Translation (moved with the zoom)
        GL.Uniform1(LocAngle, Angle);
        GL.Uniform1(LocScale, Scale * z);         // Scaling (zoom)
        GL.Uniform2(LocFlip, FlipX, FlipY);
        GL.Uniform1(LocShear, Shear);
        if (type == PrimitiveType.Points) GL.PointSize(PointSize);
        GL.BindVertexArray(vao);
        GL.DrawArrays(type, 0, count);
    }

    // replaces the vertices (used by the sparks, which change every frame)
    public void SetVertices(float[] vertices)
    {
        count = vertices.Length / 6;
        if (count == 0) return;
        GL.BindVertexArray(vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(vbo);
        GL.DeleteVertexArray(vao);
    }

    // turns pixel positions from the Raster algorithms into points
    public static Shape FromPixels(List<(int x, int y)> pts, float ppu,
                                   float r, float g, float b, float a)
    {
        var v = new List<float>();
        foreach (var p in pts)
            v.AddRange(new[] { p.x / ppu, p.y / ppu, r, g, b, a });
        return new Shape(v.ToArray(), PrimitiveType.Points);
    }

    // filled circle (triangle fan): center color fades into edge color
    public static Shape Circle(float radius,
                               float cr, float cg, float cb, float ca,
                               float er, float eg, float eb, float ea,
                               int segments = 64, float cx = 0f, float cy = 0f)
    {
        var v = new List<float> { cx, cy, cr, cg, cb, ca };
        for (int i = 0; i <= segments; i++)
        {
            float angle = 2f * MathF.PI * i / segments;
            v.AddRange(new[] { cx + radius * MathF.Cos(angle), cy + radius * MathF.Sin(angle), er, eg, eb, ea });
        }
        return new Shape(v.ToArray(), PrimitiveType.TriangleFan);
    }

    // irregular filled shape (used for continents and clouds)
    public static Shape Blob(float cx, float cy, float radius, int seed,
                             float cr, float cg, float cb, float ca,
                             float er, float eg, float eb, float ea, int segments = 24)
    {
        var rnd = new Random(seed);
        var rad = new float[segments];
        for (int i = 0; i < segments; i++)
            rad[i] = radius * (0.55f + 0.45f * (float)rnd.NextDouble());

        // smooth the edge by averaging each radius with its neighbors
        var smooth = new float[segments];
        for (int i = 0; i < segments; i++)
            smooth[i] = (rad[(i + segments - 1) % segments] + rad[i] + rad[(i + 1) % segments]) / 3f;

        var v = new List<float> { cx, cy, cr, cg, cb, ca };
        for (int i = 0; i <= segments; i++)
        {
            float angle = 2f * MathF.PI * i / segments;
            float rr = smooth[i % segments];
            v.AddRange(new[] { cx + rr * MathF.Cos(angle), cy + rr * MathF.Sin(angle), er, eg, eb, ea });
        }
        return new Shape(v.ToArray(), PrimitiveType.TriangleFan);
    }
}