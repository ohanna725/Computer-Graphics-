using System.Text.Json;
using System.Text.Json.Serialization;
using OpenTK.Graphics.OpenGL4;

// one record of predictions.json
class AsteroidData
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("diameter_km")] public double DiameterKm { get; set; }
    [JsonPropertyName("velocity_kmh")] public double VelocityKmh { get; set; }
    [JsonPropertyName("miss_distance_km")] public double MissDistanceKm { get; set; }
    [JsonPropertyName("hazardous_prediction")] public bool Hazardous { get; set; }
    [JsonPropertyName("confidence")] public double Confidence { get; set; }
    [JsonPropertyName("actual_hazardous")] public bool ActualHazardous { get; set; }
     [JsonPropertyName("observations")] public int Observations { get; set; }
}

// one asteroid on the screen
class Asteroid
{
    public AsteroidData Data;
    public float X, Y;                  // current position (used for mouse picking)
    public bool Revealed, Selected;     // revealed = the user clicked it and saw the prediction
    public bool Hovered, Frozen;        // Frozen = the asteroid stops after a click

    float radiusX, radiusY, size, speed, angle, reveal, seed;
    Shape? glow, brackets, trailGray, trailColor, hoverRing;

    static readonly float[] Red = { 1.00f, 0.27f, 0.20f };
    static readonly float[] Green = { 0.30f, 0.92f, 0.50f };
    float[] Tint => Data.Hazardous ? Red : Green;

    // the click area is bigger than the rock, so it is easier to catch
    public float PickRadius => MathF.Max(size * 2.2f, 0.07f);

    Asteroid(AsteroidData d) { Data = d; }

    public static List<Asteroid> LoadAll(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, fileName);
        if (!File.Exists(path))
        {
            Console.WriteLine("File not found: " + path);
            return new List<Asteroid>();
        }

        var list = JsonSerializer.Deserialize<List<AsteroidData>>(File.ReadAllText(path)) ?? new List<AsteroidData>();
        if (list.Count == 0) return new List<Asteroid>();

        double dMin = list.Min(a => Math.Sqrt(a.DiameterKm)), dMax = list.Max(a => Math.Sqrt(a.DiameterKm));
        double mMin = list.Min(a => Math.Sqrt(a.MissDistanceKm)), mMax = list.Max(a => Math.Sqrt(a.MissDistanceKm));
        double vMin = list.Min(a => a.VelocityKmh), vMax = list.Max(a => a.VelocityKmh);

        var result = new List<Asteroid>();
        foreach (var d in list)
        {
            var ast = new Asteroid(d);

            // farther asteroids get a bigger orbit (square root keeps the range readable)
            double t = (Math.Sqrt(d.MissDistanceKm) - mMin) / Math.Max(mMax - mMin, 1e-9);
            ast.radiusX = (float)(0.55 + t * 0.75);
            ast.radiusY = ast.radiusX * 0.71f;

            // bigger asteroids are drawn bigger
            double u = (Math.Sqrt(d.DiameterKm) - dMin) / Math.Max(dMax - dMin, 1e-9);
            ast.size = (float)(0.014 + u * 0.026);

            // faster asteroids move faster (slow enough to click on them)
            double w = (d.VelocityKmh - vMin) / Math.Max(vMax - vMin, 1e-9);
            ast.speed = (float)(0.035 + w * 0.12);

            ast.angle = (float)(new Random((int)(d.Id % 100000)).NextDouble() * 2 * Math.PI);
            ast.seed = (d.Id % 997) / 10f;
            result.Add(ast);
        }
        return result;
    }

    // creates the shapes (called again when the window size changes)
    public void Build(float ppu)
    {
        DisposeShapes();
        var t = Tint;

        // orbit path (Midpoint Ellipse): gray before the click, colored after it
        var pts = Raster.MidpointEllipse((int)(radiusX * ppu), (int)(radiusY * ppu));
        trailGray = Shape.FromPixels(pts, ppu, 0.60f, 0.65f, 0.75f, 0.30f);
        trailColor = Shape.FromPixels(pts, ppu, t[0], t[1], t[2], 0.45f);

        // soft glow that appears after the click
        glow = Shape.Circle(size * 4f, t[0], t[1], t[2], 0.45f, t[0], t[1], t[2], 0f);

        // targeting brackets (Bresenham lines) for the selected asteroid
        int s = (int)(0.05f * ppu), len = (int)(0.02f * ppu);
        var b = new List<(int x, int y)>();
        foreach (int sx in new[] { -1, 1 })
            foreach (int sy in new[] { -1, 1 })
            {
                b.AddRange(Raster.BresenhamLine(sx * s, sy * s, sx * (s - len), sy * s));
                b.AddRange(Raster.BresenhamLine(sx * s, sy * s, sx * s, sy * (s - len)));
            }
        brackets = Shape.FromPixels(b, ppu, t[0], t[1], t[2], 0.95f);
        brackets.PointSize = 2.5f;

        // hover ring (Midpoint Circle algorithm)
        hoverRing = Shape.FromPixels(Raster.MidpointCircle((int)(0.035f * ppu)), ppu, 1f, 1f, 1f, 0.55f);
    }

    // runs every frame: dt = real time, simDt = simulation time (stops when paused)
    public void Update(float time, float dt, float simDt)
    {
        if (!Frozen) angle += speed * simDt;          // movement depends on time (stops after a click)
        X = radiusX * MathF.Cos(angle);               // Translation along the elliptical orbit
        Y = radiusY * MathF.Sin(angle);

        // the color change is smooth: reveal moves slowly from 0 to 1
        reveal += ((Revealed ? 1f : 0f) - reveal) * MathF.Min(1f, dt * 7f);

        if (glow != null) { glow.X = X; glow.Y = Y; glow.Scale = reveal * (1f + 0.15f * MathF.Sin(time * 3f)); }
        if (brackets != null) { brackets.X = X; brackets.Y = Y; brackets.Scale = 1f + 0.12f * MathF.Sin(time * 4f); }
        if (hoverRing != null) { hoverRing.X = X; hoverRing.Y = Y; }
    }

    // the orbit is only visible for the asteroid under the mouse or the selected one
    public void DrawTrail()
    {
        if (Selected) { trailColor?.Draw(); trailGray?.Draw(); }
        else if (Hovered) trailGray?.Draw();
    }

    public void DrawGlow() { if (reveal > 0.02f) glow?.Draw(); }
    public void DrawBrackets() { if (Selected) brackets?.Draw(); }

    // a thin ring around the asteroid under the mouse, so the user knows it can be clicked
    public void DrawHoverRing() { if (Hovered && !Selected) hoverRing?.Draw(); }

        public void DrawRock(Rock rock, float aspect)
    {
        var t = Tint;
        float z = Shape.Zoom;                       // the rock follows the camera zoom
        rock.Draw(aspect, X * z, Y * z, size * 1.15f * z, angle * 3f, seed, t[0], t[1], t[2], reveal);   // Rotation
    }

    void DisposeShapes()
    {
        glow?.Dispose(); brackets?.Dispose(); trailGray?.Dispose(); trailColor?.Dispose(); hoverRing?.Dispose();
        glow = null; brackets = null; trailGray = null; trailColor = null; hoverRing = null;
    }

    public void Dispose() { DisposeShapes(); }
}