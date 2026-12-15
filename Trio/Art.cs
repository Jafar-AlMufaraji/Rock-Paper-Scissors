using System.Drawing.Drawing2D;

namespace Trio;

// All art uses a 200 x 160 coordinate space so it also works in the round history.
internal static class Art
{
    public static readonly Color Ink = C(0x101424), White = C(0xF5F8FF),
        Mint = C(0x46E9C0), Gold = C(0xFFCC62), Coral = C(0xFF786E),
        Muted = C(0xA4B1CB), Panel = C(0x1A2135);
    public static Color C(int hex) => Color.FromArgb(0xFF, Color.FromArgb(hex));
    public static Color Accent(Move move) => move switch
    {
        Move.Rock => Mint,
        Move.Paper => Gold,
        _ => Coral
    };
    public static Color Tone(Outcome result) => result switch
    {
        Outcome.Player => Mint,
        Outcome.Computer => Coral,
        _ => Gold
    };

    public static GraphicsPath Box(RectangleF rect, float r)
    {
        var path = new GraphicsPath();
        float d = 2 * r;
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
    public static void Tile(this Graphics g, RectangleF rect, float radius, Color fill,
        Color? stroke = null, float width = 1)
    {
        using var shape = Box(rect, radius);
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, shape);
        if (stroke is Color line)
        {
            using var pen = new Pen(line, width);
            g.DrawPath(pen, shape);
        }
    }
    public static void Dot(this Graphics g, Color color, float x, float y, float radius)
    {
        using var b = new SolidBrush(color);
        g.FillEllipse(b, x - radius, y - radius, 2 * radius, 2 * radius);
    }
    public static void Line(this Graphics g, Color color, float thickness, params PointF[] points)
    {
        using var p = new Pen(color, thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(p, points);
    }
    static void Poly(this Graphics g, Color fill, params PointF[] points)
    {
        using var b = new SolidBrush(fill);
        g.FillPolygon(b, points);
    }
    static void Outline(this Graphics g, Color color, float width, params PointF[] points)
    {
        using var pen = new Pen(color, width) { LineJoin = LineJoin.Round };
        g.DrawPolygon(pen, points);
    }
    public static void Spark(this Graphics g, float x, float y, float r, Color c)
    {
        float h = r * .23f;
        g.Poly(c, new(x, y - r), new(x + h, y - h), new(x + r, y), new(x + h, y + h),
            new(x, y + r), new(x - h, y + h), new(x - r, y), new(x - h, y - h));
    }
    public static void Logo(this Graphics g, float x, float y)
    {
        foreach (Color color in new[] { Mint, Gold, Coral })
        {
            g.Poly(color, new(x + 9, y), new(x + 19, y), new(x + 10, y + 29), new(x, y + 29));
            x += 13;
        }
    }
    public static void DrawMove(this Graphics g, Move move, float x, float y, float scale)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(scale, scale);
        g.TranslateTransform(-100, -80);
        switch (move)
        {
            case Move.Rock: Rock(g); break;
            case Move.Paper: Paper(g); break;
            case Move.Scissors: Scissors(g); break;
        }
        g.Restore(state);
    }
    static void Rock(Graphics g)
    {
        PointF[] edge = [new(21,92),new(44,46),new(82,20),new(130,25),new(162,54),
            new(180,107),new(149,134),new(68,141),new(27,122)];
        g.Poly(C(0x8897BF), edge);
        g.Poly(C(0xD4E3FC), edge[0], edge[1], edge[2], edge[3], new(103, 51), new(59, 64));
        g.Poly(C(0xB1C2E4), edge[0], new(59, 64), new(103, 51), new(87, 100), new(49, 114), edge[8]);
        g.Poly(C(0x7385AE), new(87, 100), new(103, 51), new(142, 80), new(131, 116));
        g.Poly(C(0x596A96), edge[3], edge[4], edge[5], new(142, 80), new(103, 51));
        g.Poly(C(0x384872), new(142, 80), edge[5], edge[6], edge[7], new(131, 116));
        g.Poly(C(0x53638C), edge[8], new(49, 114), new(87, 100), new(131, 116), edge[7]);
        g.Poly(C(0xFCFFFF), new(44, 46), new(82, 20), new(130, 25), new(84, 29), new(51, 51), new(24, 89));
        g.Line(C(0x445983), 4, new(91, 24), new(75, 43), new(83, 47), new(66, 72));
        g.Line(C(0xDEE9FF), 4, new(64, 83), new(79, 65));
        g.Line(C(0xDEE9FF), 4, new(48, 87), new(56, 77));
        g.Line(C(0x354465), 4, new(161, 103), new(146, 114));
        g.Outline(Ink, 6, edge);
    }
    static void Paper(Graphics g)
    {
        g.TranslateTransform(100, 80);
        g.RotateTransform(13);
        g.TranslateTransform(-100, -80);
        PointF[] back = [new(36, 39), new(135, 9), new(168, 124), new(69, 151)];
        g.Poly(C(0xAAC1E2), back);
        g.Outline(Ink, 5, back);
        PointF[] page = [new(51, 13), new(122, 13), new(151, 42), new(151, 145), new(51, 145)];
        g.Poly(C(0xFFFBEC), page);
        g.Poly(C(0xE2E4E8), new(56, 137), new(132, 126), new(151, 56), new(151, 145), new(56, 145));
        g.Line(C(0xFF9C8B), 3, new(72, 16), new(72, 141));
        for (int y = 53; y <= 120; y += 16)
            g.Line(C(0x849BCC), 3.2f, new(61, y), new(y == 117 ? 110 : 137, y));
        g.Poly(C(0xCBD5ED), new(122, 13), new(122, 42), new(151, 42));
        g.Line(Ink, 4, new(122, 14), new(122, 42), new(150, 42));
        g.Outline(Ink, 5.5f, page);
    }
    static void Scissors(Graphics g)
    {
        g.TranslateTransform(100, 80);
        g.RotateTransform(30);
        g.TranslateTransform(-100, -80);
        for (int side = 0; side <= 1; side++)
        {
            var state = g.Save();
            if (side == 1) { g.TranslateTransform(200, 0); g.ScaleTransform(-1, 1); }
            PointF[] blade = [new(59, -2), new(71, 5), new(116, 75), new(133, 106), new(112, 114), new(67, 28)];
            g.Poly(side == 0 ? C(0x9DACD1) : C(0xD4E3FF), blade);
            g.Poly(White, new(60, 1), new(71, 8), new(111, 71), new(97, 60));
            g.Outline(Ink, 5, blade);
            g.Line(Ink, 22, new(117, 91), new(125, 108));
            g.Line(C(0xFF604F), 12, new(117, 91), new(125, 108));
            foreach (var (color, width) in new[] { (Ink, 22f), (C(0xD53E42), 12f), (C(0xFF7463), 8f) })
            {
                using var pen = new Pen(color, width);
                g.DrawEllipse(pen, 112, width == 8 ? 100 : 102, 38, 45);
            }
            using var shine = new Pen(C(0xFFCCB3), 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(shine, 111, 98, 40, 46, 277, 60);
            g.Restore(state);
        }
        g.Dot(Ink, 100, 71, 12);
        g.Dot(C(0xFFCE62), 100, 71, 7.5f);
        g.Line(Ink, 2.6f, new(98, 73), new(102, 69));
    }
    public static void Avatar(this Graphics g, bool human, float x, float y)
    {
        Color c = human ? Mint : Coral;
        g.Dot(Color.FromArgb(24, c), x, y, 32);
        if (human)
        {
            g.Dot(c, x, y - 8, 9);
            g.Tile(new(x - 16, y + 5, 32, 12), 6, c);
        }
        else
        {
            g.Line(c, 3, new(x, y - 14), new(x, y - 20));
            g.Dot(c, x, y - 20, 3);
            g.Tile(new(x - 18, y - 13, 36, 28), 8, c);
            g.Tile(new(x - 13, y - 7, 26, 14), 6, Ink);
            g.Dot(c, x - 6, y, 2.6f);
            g.Dot(c, x + 6, y, 2.6f);
        }
    }
    public static void Speaker(this Graphics g, bool on)
    {
        Color c = on ? White : Muted;
        g.Poly(c, new(9, 16), new(14, 16), new(21, 10), new(21, 32), new(14, 26), new(9, 26));
        if (on)
        {
            using var pen = new Pen(c, 2.2f);
            g.DrawArc(pen, 15, 14, 13, 14, -55, 110);
            g.DrawArc(pen, 10, 9, 23, 24, -48, 96);
        }
        else
        {
            g.Line(c, 2, new(26, 18), new(33, 25));
            g.Line(c, 2, new(26, 25), new(33, 18));
        }
    }
}
