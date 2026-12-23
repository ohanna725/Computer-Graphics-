using OpenTK.Graphics.OpenGL4;

// a comet that flies across the sky from time to time
// - the tail is drawn with GL_LINES        (4th primitive type)
// - every second flight is mirrored        (Reflection)
// - the tail sways while it flies          (Shearing)
// - small sparks fall behind it            (particles, drawn with GL_POINTS)
class Comet
{
    class Spark { public float X, Y, VX, VY, Life, MaxLife; }

    Shape? head, glow, tail, sparks;
    readonly Random rnd = new Random(11);
    readonly List<Spark> list = new List<Spark>();
    const int MaxSparks = 160;

    bool active, mirrored;
    float waitTimer = 4f;                 // seconds until the next flight
    float px, py, vx, vy, angle, age;
    int flights = 0;

    public void Build()
    {
        Dispose();

        // tail: many lines. each one starts near the head (bright) and ends far behind it (invisible)
        var t = new List<float>();
        int n = 18;
        for (int i = 0; i < n; i++)
        {
            float k = (i - (n - 1) / 2f) / ((n - 1) / 2f);        // from -1 to 1
            float len = 0.40f - MathF.Abs(k) * 0.16f;             // the middle lines are longer
            float a = 0.60f - MathF.Abs(k) * 0.35f;
            t.AddRange(new[] { 0f, k * 0.006f, 0.90f, 0.97f, 1f, a });
            t.AddRange(new[] { -len, k * 0.045f, 0.35f, 0.65f, 1f, 0f });
        }
        tail = new Shape(t.ToArray(), PrimitiveType.Lines);

        glow = Shape.Circle(0.055f, 0.70f, 0.90f, 1f, 0.45f, 0.70f, 0.90f, 1f, 0f);
        head = Shape.Circle(0.013f, 1f, 1f, 1f, 1f, 0.75f, 0.90f, 1f, 1f);
        sparks = new Shape(new float[6], PrimitiveType.Points) { PointSize = 2.5f };
    }

    void Launch(float aspect)
    {
        mirrored = (flights % 2 == 1);        // every second flight is a mirror image
        flights++;

        float a = -0.30f + (rnd.NextSingle() - 0.5f) * 0.20f;     // flight angle (going down)
        float speed = 0.75f + rnd.NextSingle() * 0.20f;

        angle = mirrored ? -a : a;
        vx = MathF.Cos(a) * speed * (mirrored ? -1f : 1f);
        vy = MathF.Sin(a) * speed;
        px = mirrored ? aspect + 0.5f : -aspect - 0.5f;           // starts outside the screen
        py = 0.30f + rnd.NextSingle() * 0.50f;
        age = 0f;
        active = true;
    }

    // simDt = simulation time (0 when paused)
    public void Update(float simDt, float aspect)
    {
        if (!active)
        {
            waitTimer -= simDt;
            if (waitTimer <= 0f) Launch(aspect);
        }
        else
        {
            age += simDt;
            px += vx * simDt;                  // Translation
            py += vy * simDt;

            if (MathF.Abs(px) > aspect + 0.6f || py < -1.3f)
            {
                active = false;
                waitTimer = 7f + rnd.NextSingle() * 5f;
            }

            // new sparks behind the head
            float len = MathF.Sqrt(vx * vx + vy * vy);
            float bx = -vx / len, by = -vy / len;                  // direction behind the comet
            int spawn = simDt > 0f ? 2 : 0;
            for (int i = 0; i < spawn && list.Count < MaxSparks; i++)
            {
                float back = rnd.NextSingle() * 0.05f;
                list.Add(new Spark
                {
                    X = px + bx * back, Y = py + by * back,
                    VX = bx * 0.04f + (rnd.NextSingle() - 0.5f) * 0.06f,
                    VY = by * 0.04f + (rnd.NextSingle() - 0.5f) * 0.06f,
                    MaxLife = 0.6f + rnd.NextSingle() * 0.7f
                });
                list[list.Count - 1].Life = list[list.Count - 1].MaxLife;
            }
        }

        // move the sparks and remove the ones that finished their life
        for (int i = list.Count - 1; i >= 0; i--)
        {
            var s = list[i];
            s.X += s.VX * simDt;
            s.Y += s.VY * simDt;
            s.Life -= simDt;
            if (s.Life <= 0f) list.RemoveAt(i);
        }

        // send the sparks to the graphics card (position + color with fading alpha)
        var v = new float[list.Count * 6];
        for (int i = 0; i < list.Count; i++)
        {
            var s = list[i];
            float f = s.Life / s.MaxLife;
            v[i * 6] = s.X; v[i * 6 + 1] = s.Y;
            v[i * 6 + 2] = 0.65f + 0.35f * f; v[i * 6 + 3] = 0.85f + 0.15f * f; v[i * 6 + 4] = 1f;
            v[i * 6 + 5] = f * 0.9f;
        }
        sparks?.SetVertices(v);

        // place the comet shapes
        if (active && tail != null && glow != null && head != null)
        {
            float fx = mirrored ? -1f : 1f;                        // Reflection (flip on the x axis)
            foreach (var s in new[] { tail, glow, head })
            {
                s.X = px; s.Y = py; s.Angle = angle; s.FlipX = fx;
            }
            tail.Shear = 0.30f * MathF.Sin(age * 4f);              // Shearing: the tail sways
        }
    }

    public void Draw()
    {
        sparks?.Draw();
        if (active) { tail?.Draw(); glow?.Draw(); head?.Draw(); }
    }

    public void Dispose()
    {
        head?.Dispose(); glow?.Dispose(); tail?.Dispose(); sparks?.Dispose();
        head = null; glow = null; tail = null; sparks = null;
        list.Clear();
    }
}