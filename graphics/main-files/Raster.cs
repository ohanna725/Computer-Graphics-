// classic rasterization algorithms from the course
// each one returns a list of pixel positions (x, y) relative to the center
static class Raster
{
    // Bresenham line algorithm (works in all directions)
    public static List<(int x, int y)> BresenhamLine(int x0, int y0, int x1, int y1)
    {
        var pts = new List<(int x, int y)>();
        int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;
        while (true)
        {
            pts.Add((x0, y0));
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
        return pts;
    }

    // Midpoint circle algorithm: compute one octant, mirror it 8 times
    public static List<(int x, int y)> MidpointCircle(int r)
    {
        var pts = new List<(int x, int y)>();
        int x = 0, y = r, d = 1 - r;
        while (x <= y)
        {
            Add8(pts, x, y);
            if (d < 0) d += 2 * x + 3;
            else { d += 2 * (x - y) + 5; y--; }
            x++;
        }
        return pts;
    }

    // Midpoint ellipse algorithm: two regions, mirror one quadrant 4 times
    public static List<(int x, int y)> MidpointEllipse(int rx, int ry)
    {
        var pts = new List<(int x, int y)>();
        long rx2 = (long)rx * rx, ry2 = (long)ry * ry;
        int x = 0, y = ry;
        long px = 0, py = 2 * rx2 * y;

        // region 1: slope smaller than 1
        double p1 = ry2 - rx2 * ry + 0.25 * rx2;
        while (px < py)
        {
            Add4(pts, x, y);
            x++;
            px += 2 * ry2;
            if (p1 < 0) p1 += ry2 + px;
            else { y--; py -= 2 * rx2; p1 += ry2 + px - py; }
        }

        // region 2: slope bigger than 1
        double p2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1.0) * (y - 1.0) - rx2 * ry2;
        while (y >= 0)
        {
            Add4(pts, x, y);
            y--;
            py -= 2 * rx2;
            if (p2 > 0) p2 += rx2 - py;
            else { x++; px += 2 * ry2; p2 += rx2 - py + px; }
        }
        return pts;
    }

    static void Add8(List<(int x, int y)> p, int x, int y)
    {
        p.Add((x, y)); p.Add((-x, y)); p.Add((x, -y)); p.Add((-x, -y));
        p.Add((y, x)); p.Add((-y, x)); p.Add((y, -x)); p.Add((-y, -x));
    }

    static void Add4(List<(int x, int y)> p, int x, int y)
    {
        p.Add((x, y)); p.Add((-x, y)); p.Add((x, -y)); p.Add((-x, -y));
    }
}