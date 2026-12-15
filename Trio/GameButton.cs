using System.Drawing.Drawing2D;
using System.Drawing.Text;
using static Trio.Art;

namespace Trio;

internal static class Typography
{
    // Pixel fonts keep coordinates consistent with the scalable drawing surface.
    public static void Label(this Graphics g, string text, float x, float y, float size, Color color,
        bool bold = true, bool heavy = false)
    {
        using var font = new Font(heavy ? "Segoe UI Black" : "Segoe UI", size,
            bold && !heavy ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(color);
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            FormatFlags = text.Any(c => c >= 0x600 && c <= 0x6ff) ? StringFormatFlags.DirectionRightToLeft : 0
        };
        g.DrawString(text, font, brush, x, y, format);
    }
}

internal sealed class GameButton : Button
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal RectangleF DesignBounds { get; set; }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Move? Choice { get; init; }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool SelectedMove { get; set; }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool SoundOn { get; set; }
    bool hover, pressed;

    public GameButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Ink;
        Cursor = Cursors.Hand;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); pressed = true; Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; base.OnMouseUp(e); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); pressed = false; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Choice != null || Name == "Replay" ? C(0x1A2035) : Ink);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        float w = DesignBounds.Width, h = DesignBounds.Height;
        if (w <= 0 || h <= 0) return;
        g.ScaleTransform(Width / w, Height / h);
        bool hot = Enabled && (hover || (Focused && ShowFocusCues));
        if (Choice is Move move)
        {
            DrawChoice(g, move, hot, w, h);
            return;
        }
        bool replay = Name == "Replay";
        g.Tile(new(2, 2, w - 4, h - 4), replay ? 18 : 13,
            replay ? (hot ? White : Mint) : (hot ? C(0x323E59) : Art.Panel),
            hot ? White : replay ? Mint : C(0x354059), 1.5f);
        if (Name == "Sound") g.Speaker(SoundOn);
        else g.Label(Text, w / 2, h / 2 + (pressed ? 2 : 0), replay ? 23 : 16, replay ? Ink : White);
    }

    void DrawChoice(Graphics g, Move move, bool hot, float w, float h)
    {
        bool selected = SelectedMove;
        Color accent = Accent(move);
        bool dim = !Enabled && !selected;
        var rect = new RectangleF(2, pressed ? 5 : 2, w - 4, h - 6);
        g.Tile(rect, 15, hot || selected ? C(0x30435A) : C(0x222E45),
            hot ? White : selected ? accent : C(0x485973), selected || hot ? 2.5f : 1.2f);
        if (selected) g.Tile(rect, 15, Color.FromArgb(30, accent));
        float cx = w / 2;
        float cy = rect.Top + 29;
        float size = move switch { Trio.Move.Scissors => .29f, Trio.Move.Paper => .32f, _ => .36f };
        g.DrawMove(move, cx, cy, size * (hot ? 1.07f : 1));
        g.Label(Text, cx, rect.Top + 68, 16, selected ? accent : White);
        g.Label(((int)move).ToString(), 14, rect.Top + 13, 12, Muted);
        if (dim) g.Tile(rect, 15, Color.FromArgb(145, Ink));
    }
}
