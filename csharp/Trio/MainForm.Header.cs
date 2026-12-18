using static Trio.Art;

namespace Trio;

public sealed partial class MainForm
{
    private void DrawHeader(Graphics g)
    {
        g.Logo(56, 30);
        g.Label("TRIO", 158, 43, 35, White, heavy: true);
        g.Line(C(0x36425B), 1.5f, new(220, 31), new(220, 58));
        g.Label(T("حجر  •  ورقة  •  مقص", "Rock Paper Scissors"), 320, 44, 17, Muted);

        g.Tile(new(56, 90, 888, 112), 24, Art.Panel, C(0x303B55));
        DrawScoreSide(g, 116, 1, !arabic);
        DrawScoreSide(g, 884, -1, arabic);

        var rounds = Game.Rounds;
        int current = Math.Min(Match.Length, rounds.Count + (roll is { Stopped: true } ? 0 : 1));
        g.Label(T($"الجولة {current} من {Match.Length}", $"ROUND  {current} / {Match.Length}"),
            500, 121, 17, White);
        for (int i = 0; i < Match.Length; i++)
        {
            float x = 500 + (i - (Match.Length - 1) / 2f) * (arabic ? -40 : 40);
            Color color = i < rounds.Count ? Tone(rounds[i].Result) : i == rounds.Count ? White : C(0x3B4865);
            g.Tile(new(x - 16, 146, 32, 6), 3, color);
        }
        g.Label(T($"التعادل   {Game.Draws}", $"Draws   {Game.Draws}"), 500, 172, 15, Muted);
    }

    private void DrawScoreSide(Graphics g, float x, int direction, bool human)
    {
        g.Avatar(human, x, 146);
        g.Label(human ? T("أنت", "You") : T("الحاسوب", "Computer"), x + direction * 108, 145, 22, White);
        g.Label((human ? Game.Wins : Game.Losses).ToString(), x + direction * 225, 143, 53,
            human ? Mint : Coral, heavy: true);
        float divider = x + direction * 278;
        g.Line(C(0x35405A), 1.5f, new(divider, 118), new(divider, 174));
    }
}
