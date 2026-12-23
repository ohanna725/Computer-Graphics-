using System.Globalization;
using OpenTK.Graphics.OpenGL4;

// the information panel: a tiny 5x7 pixel font and rectangles, all built from triangles
class Hud
{
    Shape? shape;
    readonly List<float> v = new List<float>();
    float W, H, aspect;
    bool draw;                                   // false = only measure the layout

    static readonly float[] White = { 0.95f, 0.97f, 1.00f, 1f };
    static readonly float[] Dim = { 0.66f, 0.72f, 0.86f, 1f };
    static readonly float[] PanelBg = { 0.02f, 0.03f, 0.08f, 0.94f };
    static readonly float[] Border = { 0.32f, 0.48f, 0.80f, 0.70f };
    static readonly float[] Track = { 0.14f, 0.17f, 0.27f, 1f };
    static readonly float[] StripBg = { 0.02f, 0.03f, 0.08f, 0.70f };
    static readonly float[] Red = { 1.00f, 0.30f, 0.24f, 1f };
    static readonly float[] Green = { 0.32f, 0.95f, 0.52f, 1f };
    static readonly float[] Amber = { 1.00f, 0.74f, 0.22f, 1f };
    static readonly float[] Blue = { 0.45f, 0.70f, 1.00f, 1f };

    public void Draw() { shape?.Draw(); }
    public void Dispose() { shape?.Dispose(); shape = null; }

    // rebuilds the whole HUD (called only when something changes, not every frame)
    public void Rebuild(int width, int height, Asteroid? sel, int total, bool paused, float speed)
    {
        W = width; H = height; aspect = W / H;
        int u = height >= 1300 ? 3 : 2;          // size of one font pixel on the screen
        float margin = 20;
        v.Clear();

        // top left: title, subtitle and the simulation status
        draw = true;
        string sub = total + " NEAR-EARTH OBJECTS | NOT TO SCALE";
        string status = paused ? "PAUSED" : "SPEED " + speed.ToString("0.0#", CultureInfo.InvariantCulture) + "X";
        float tw = Math.Max(TextW("ASTEROID WATCH", u + 1), TextW(sub, u));
        float th = 7 * (u + 1) + 3 * u + 7 * u + 3 * u + 7 * u;
        Quad(margin - 10, margin - 10, tw + 20, th + 20, StripBg);
        float ty = margin;
        Text("ASTEROID WATCH", margin, ty, u + 1, White); ty += 7 * (u + 1) + 3 * u;
        Text(sub, margin, ty, u, Dim); ty += 7 * u + 3 * u;
        Text(status, margin, ty, u, paused ? Amber : Blue);

        // bottom left: controls
        int maxChars = (int)((W - 2 * margin) / (6 * u));
         var lines = Wrap("CLICK: SELECT | WHEEL: ZOOM | SPACE: PAUSE | UP/DOWN: SPEED | R: RESET | ESC: EXIT", maxChars);
        float lineH = 7 * u + 3 * u;
        float cy = H - margin - lines.Count * lineH + 3 * u;
        Quad(margin - 10, cy - 8, 6 * u * Math.Min(maxChars, 72) + 20, lines.Count * lineH + 10, StripBg);
        foreach (var line in lines) { Text(line, margin, cy, u, Dim); cy += lineH; }

        // right: the information panel (measure first, then draw)
        float pw = 24 * 6 * u + 14 * u;
        float px = W - pw - margin, py = margin;
        draw = false;
        float ph = Panel(px, py, pw, u, sel);
        draw = true;
        Quad(px - 1, py - 1, pw + 2, ph + 2, Border);
        Quad(px, py, pw, ph, PanelBg);
        float[] accent = sel == null ? Blue : (sel.Data.Hazardous ? Red : Green);
        Quad(px, py, pw, 2 * u, accent);
        Panel(px, py, pw, u, sel);

        shape?.Dispose();
        shape = new Shape(v.ToArray(), PrimitiveType.Triangles);
    }

    // the content of the panel; returns its height
    float Panel(float px, float py, float pw, int u, Asteroid? sel)
    {
        float pad = 7 * u;
        float x = px + pad, inner = pw - 2 * pad;
        float y = py + pad + 2 * u;

        if (sel == null)
        {
            Text("ASTEROID WATCH", x, y, u + 1, White); y += 7 * (u + 1) + 4 * u;
            string[] paragraphs =
            {
                "CLICK ANY ASTEROID TO SEE WHAT THE MODEL PREDICTS: HAZARDOUS OR SAFE.",
                "ALL ASTEROIDS STAY GRAY UNTIL YOU CLICK THEM.",
                "THE ASTEROID STOPS SO YOU CAN READ ITS DATA."
            };
            foreach (var p in paragraphs)
            {
                foreach (var line in Wrap(p, (int)(inner / (6 * u))))
                { Text(line, x, y, u, Dim); y += 7 * u + 3 * u; }
                y += 3 * u;
            }
            return y - py + pad - 3 * u;
        }

        var d = sel.Data;
        float[] tint = d.Hazardous ? Red : Green;

        // local helper: a small label with the value under it
        void Row(string label, string value)
        {
            Text(label, x, y, u, Dim); y += 7 * u + 2 * u;
            int sv = Fit(value, inner, u + 1, u);
            Text(value, x, y, sv, White); y += 7 * sv + 5 * u;
        }

        Text("SELECTED OBJECT", x, y, u, Dim); y += 7 * u + 3 * u;
        int sn = Fit(d.Name, inner, u + 1, u);
        Text(d.Name, x, y, sn, White); y += 7 * sn + 5 * u;

        Text("MODEL PREDICTION", x, y, u, Dim); y += 7 * u + 2 * u;
        string verdict = d.Hazardous ? "HAZARDOUS" : "SAFE";
        int sp = Fit(verdict, inner, u + 2, u);
        Text(verdict, x, y, sp, tint); y += 7 * sp + 4 * u;

        // confidence bar
        string conf = d.Confidence.ToString("0.#", CultureInfo.InvariantCulture) + "%";
        Text("CONFIDENCE " + conf, x, y, u, White); y += 7 * u + 2 * u;
        Quad(x, y, inner, 3 * u, Track);
        Quad(x, y, inner * Math.Clamp((float)d.Confidence / 100f, 0f, 1f), 3 * u, tint);
        y += 3 * u + 5 * u;

        Quad(x, y, inner, 1, Border); y += 5 * u;

        Row("ASTEROID ID", d.Id.ToString(CultureInfo.InvariantCulture));
        Row("DIAMETER", d.DiameterKm.ToString("0.000", CultureInfo.InvariantCulture) + " KM");
        Row("VELOCITY", d.VelocityKmh.ToString("N0", CultureInfo.InvariantCulture) + " KM/H");
        Row("MISS DISTANCE", d.MissDistanceKm.ToString("N0", CultureInfo.InvariantCulture) + " KM");
        if (d.Observations > 0)
            Row("OBSERVATIONS", d.Observations.ToString(CultureInfo.InvariantCulture));

        Quad(x, y, inner, 1, Border); y += 5 * u;

        // compare the model with the real label of the dataset
        Text("REAL LABEL: " + (d.ActualHazardous ? "HAZARDOUS" : "SAFE"), x, y, u, White); y += 7 * u + 3 * u;
        bool ok = d.Hazardous == d.ActualHazardous;
        Text(ok ? "MODEL IS CORRECT" : "MODEL IS WRONG HERE", x, y, u, ok ? Green : Amber); y += 7 * u;

        return y - py + pad;
    }

    // ---------- drawing helpers ----------

    // a rectangle in screen pixels (origin at the top left), built from two triangles
    // the corners are rounded to whole pixels, so the letters stay sharp
    void Quad(float x, float y, float w, float h, float[] c)
    {
        if (!draw) return;
        float ax = MathF.Round(x), ay = MathF.Round(y);
        float bx = MathF.Round(x + w), by = MathF.Round(y + h);
        if (bx <= ax) bx = ax + 1;
        if (by <= ay) by = ay + 1;

        float x0 = (ax / W * 2f - 1f) * aspect, x1 = (bx / W * 2f - 1f) * aspect;
        float y0 = 1f - ay / H * 2f, y1 = 1f - by / H * 2f;
        P(x0, y0, c); P(x1, y0, c); P(x1, y1, c);
        P(x0, y0, c); P(x1, y1, c); P(x0, y1, c);
    }

    void P(float x, float y, float[] c)
    {
        v.Add(x); v.Add(y); v.Add(c[0]); v.Add(c[1]); v.Add(c[2]); v.Add(c[3]);
    }

    // text: every lit pixel of every letter becomes a small rectangle
    void Text(string s, float x, float y, int sc, float[] c)
    {
        if (!draw) return;
        foreach (char ch in s.ToUpperInvariant())
        {
            var g = Font.TryGetValue(ch, out var found) ? found : Font['?'];
            for (int r = 0; r < 7; r++)
            {
                int col = 0;
                while (col < 5)
                {
                    if (g[r][col] == '#')
                    {
                        int start = col;
                        while (col < 5 && g[r][col] == '#') col++;
                        Quad(x + start * sc, y + r * sc, (col - start) * sc, sc, c);
                    }
                    else col++;
                }
            }
            x += 6 * sc;
        }
    }

    static float TextW(string s, int sc) { return s.Length == 0 ? 0 : s.Length * 6 * sc - sc; }

    // the biggest size (between max and min) that makes the text fit in the given width
    static int Fit(string s, float maxW, int max, int min)
    {
        for (int sc = max; sc > min; sc--) if (TextW(s, sc) <= maxW) return sc;
        return min;
    }

    static List<string> Wrap(string text, int maxChars)
    {
        var lines = new List<string>();
        string line = "";
        foreach (var w in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length == 0) line = w;
            else if (line.Length + 1 + w.Length <= maxChars) line += " " + w;
            else { lines.Add(line); line = w; }
        }
        if (line.Length > 0) lines.Add(line);
        return lines;
    }

    // ---------- the font: each letter is 7 rows of 5 pixels ('#' = lit) ----------

    static string[] G(params string[] rows) { return rows; }

    static readonly Dictionary<char, string[]> Font = new Dictionary<char, string[]>
    {
        [' '] = G(".....", ".....", ".....", ".....", ".....", ".....", "....."),
        ['A'] = G(".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"),
        ['B'] = G("####.", "#...#", "#...#", "####.", "#...#", "#...#", "####."),
        ['C'] = G(".###.", "#...#", "#....", "#....", "#....", "#...#", ".###."),
        ['D'] = G("####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####."),
        ['E'] = G("#####", "#....", "#....", "####.", "#....", "#....", "#####"),
        ['F'] = G("#####", "#....", "#....", "####.", "#....", "#....", "#...."),
        ['G'] = G(".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".###."),
        ['H'] = G("#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"),
        ['I'] = G(".###.", "..#..", "..#..", "..#..", "..#..", "..#..", ".###."),
        ['J'] = G("..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.."),
        ['K'] = G("#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#"),
        ['L'] = G("#....", "#....", "#....", "#....", "#....", "#....", "#####"),
        ['M'] = G("#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#"),
        ['N'] = G("#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#"),
        ['O'] = G(".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."),
        ['P'] = G("####.", "#...#", "#...#", "####.", "#....", "#....", "#...."),
        ['Q'] = G(".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#"),
        ['R'] = G("####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#"),
        ['S'] = G(".####", "#....", "#....", ".###.", "....#", "....#", "####."),
        ['T'] = G("#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."),
        ['U'] = G("#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."),
        ['V'] = G("#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.."),
        ['W'] = G("#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#"),
        ['X'] = G("#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#"),
        ['Y'] = G("#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.."),
        ['Z'] = G("#####", "....#", "...#.", "..#..", ".#...", "#....", "#####"),
        ['0'] = G(".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###."),
        ['1'] = G("..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###."),
        ['2'] = G(".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####"),
        ['3'] = G("#####", "...#.", "..#..", "...#.", "....#", "#...#", ".###."),
        ['4'] = G("...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."),
        ['5'] = G("#####", "#....", "####.", "....#", "....#", "#...#", ".###."),
        ['6'] = G("..##.", ".#...", "#....", "####.", "#...#", "#...#", ".###."),
        ['7'] = G("#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..."),
        ['8'] = G(".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."),
        ['9'] = G(".###.", "#...#", "#...#", ".####", "....#", "...#.", ".##.."),
        ['.'] = G(".....", ".....", ".....", ".....", ".....", ".##..", ".##.."),
        [','] = G(".....", ".....", ".....", ".....", ".##..", "..#..", ".#..."),
        [':'] = G(".....", ".##..", ".##..", ".....", ".##..", ".##..", "....."),
        ['-'] = G(".....", ".....", ".....", "#####", ".....", ".....", "....."),
        ['%'] = G("##..#", "##..#", "...#.", "..#..", ".#...", "#..##", "#..##"),
        ['('] = G("..#..", ".#...", "#....", "#....", "#....", ".#...", "..#.."),
        [')'] = G("..#..", "...#.", "....#", "....#", "....#", "...#.", "..#.."),
        ['/'] = G("....#", "....#", "...#.", "..#..", ".#...", "#....", "#...."),
        ['|'] = G("..#..", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."),
        ['+'] = G(".....", "..#..", "..#..", "#####", "..#..", "..#..", "....."),
        ['='] = G(".....", ".....", "#####", ".....", "#####", ".....", "....."),
        ['_'] = G(".....", ".....", ".....", ".....", ".....", ".....", "#####"),
        ['!'] = G("..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.."),
        ['?'] = G(".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.."),
        ['\''] = G("..#..", "..#..", ".#...", ".....", ".....", ".....", "....."),
    };
}