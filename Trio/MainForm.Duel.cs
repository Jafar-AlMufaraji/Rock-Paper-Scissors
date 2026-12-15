using System.Drawing.Drawing2D;
using static Trio.Art;

namespace Trio;

public sealed partial class MainForm
{
    private const int DuelTop = 194;
    private const int BoardWidth = 1000, BoardHeight = DuelTop + 570;
    private const float LeftSide = 245, RightSide = BoardWidth - LeftSide;
    private float PlayerX => arabic ? RightSide : LeftSide;
    private string Choosing => T("الحاسوب يختار…", "Computer is choosing…");
    private Move preview = Trio.Move.Rock;

    private void PreviewMove(Move choice)
    {
        if (roll != null || Game.Winner != null) return;
        preview = choice;
        foreach (var b in moves)
        {
            b.SelectedMove = b.Choice == preview;
            b.Invalidate();
        }
        Invalidate();
    }

    private void DrawDuel(Graphics g)
    {
        bool finished = Game.Winner != null && roll == null;
        Outcome? result = finished ? Game.Winner :
            roll is { Stopped: true } ? Game.Rounds[^1].Result : null;
        Color accent = result is Outcome o ? Tone(o) : Gold;
        string title = result is Outcome r ? WinnerText(r, finished)
            : roll != null ? Choosing : T("اختر حركتك", "Choose your move");
        g.Label(title, 500, 43, finished ? 28 : 30, result.HasValue ? accent : White);
        g.Spark(300, 45, 8, accent);
        g.Spark(700, 45, 8, accent);

        Move? computer = roll?.Current ?? (finished ? Game.Rounds[^1].Computer : null);
        DrawSide(g, PlayerX, true, roll?.Player ?? preview, result);
        DrawSide(g, BoardWidth - PlayerX, false, computer, result);

        g.Dot(Art.Panel, 500, 253, 47);
        using var ring = new Pen(C(0x37415A), 4);
        g.DrawEllipse(ring, 454, 207, 92, 92);
        float progress = roll?.Progress ?? (finished ? 1 : 0);
        using var sweep = new Pen(accent, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        if (progress > 0) g.DrawArc(sweep, 454, 207, 92, 92, -90, 360 * progress);
        g.Label("VS", 500, 251, 30, White, heavy: true);
    }

    private void DrawSide(Graphics g, float x, bool human, Move? choice, Outcome? result)
    {
        Color color = human ? Mint : Coral;
        bool highlight = result == (human ? Outcome.Player : Outcome.Computer) || result == Outcome.Draw;
        bool rolling = !human && roll is { Stopped: false };
        Color edge = highlight ? Gold : color;
        RectangleF card = new(x - 189, 90, 378, 324);
        g.Tile(new(card.X, card.Y + 5, card.Width, card.Height), 24, Color.FromArgb(75, edge));
        using var outline = Box(card, 24);
        using var wash = new LinearGradientBrush(card, human ? C(0x1B4046) : C(0x472C40), C(0x1A2035), 90f);
        wash.Blend = new Blend { Positions = [0f, .68f, 1f], Factors = [0f, 1f, 1f] };
        g.FillPath(wash, outline);
        using var rim = new Pen(Color.FromArgb(highlight ? 255 : 145, edge), highlight ? 3 : 1.5f);
        g.DrawPath(rim, outline);
        g.Label(human ? T("أنت", "You") : T("الحاسوب", "Computer"), x, 117, 20, color);
        const float y = 220;
        g.Dot(Color.FromArgb(23, color), x, y, 80);
        if (rolling)
        {
            for (int sign = -1; sign <= 1; sign += 2)
            {
                float side = x + sign * 145;
                g.Line(color, 4, new(side, y - 10), new(side - sign * 10, y), new(side, y + 10));
                g.Line(Color.FromArgb(95, color), 3, new(side + sign * 11, y - 8), new(side + sign, y), new(side + sign * 11, y + 8));
            }
        }
        else
        {
            float size = 9 + 13 * (roll?.Bounce ?? 0);
            g.Spark(x - 121, y - 28, size, edge);
            g.Spark(x + 113, y + 29, size + 2, edge);
            g.Spark(x + 128, y + 8, size * .55f, White);
        }

        if (choice is Move move)
        {
            var state = g.Save();
            g.SetClip(new RectangleF(x - 120, y - 84, 240, 168), CombineMode.Intersect);
            const float distance = 174;
            float offset = rolling ? distance * roll!.Slide : 0;
            DrawSymbol(move, y + offset, human ? 1 : 1 + .11f * (roll?.Bounce ?? 0));
            if (offset > 0) DrawSymbol(roll!.Next, y + offset - distance, 1);
            g.Restore(state);
        }
        else
        {
            using var halo = new Pen(Color.FromArgb(90, Coral), 2) { DashStyle = DashStyle.Dash };
            g.DrawEllipse(halo, x - 71, y - 71, 142, 142);
            g.Label("?", x, y - 5, 100, Coral, heavy: true);
        }

        if (!human)
        {
            if (choice == null || rolling)
            {
                Move? focused = rolling && roll!.Slide >= .5f ? roll.Next : choice;
                for (int i = 1; i <= 3; i++)
                {
                    float center = x + (i - 2) * (arabic ? -62 : 62);
                    bool active = (Move)i == focused;
                    if (active) g.Tile(new(center - 25, 319, 50, 43), 12, Color.FromArgb(40, color), color, 1.6f);
                    g.DrawMove((Move)i, center, 340, active ? .205f : .17f);
                }
                g.Label(rolling ? T("جارٍ الاختيار…", "Choosing…") : T("بانتظار اختيارك", "Waiting for your move"), x, 381, 16, Muted);
            }
            else g.Label(TitleFor(choice.Value), x, 352, 25, White);
        }

        void DrawSymbol(Move symbol, float center, float factor)
        {
            float size = symbol switch { Trio.Move.Scissors => .81f, Trio.Move.Paper => .93f, _ => 1.0f };
            g.DrawMove(symbol, x, center, size * factor);
        }
    }
}
