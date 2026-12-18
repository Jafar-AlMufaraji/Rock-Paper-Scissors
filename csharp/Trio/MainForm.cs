using System.Drawing.Drawing2D;
using System.Drawing.Text;
using static Trio.Art;

namespace Trio;

public sealed partial class MainForm : Form
{
    private readonly GameButton[] moves;
    private readonly GameButton language, sound, replay;
    private readonly System.Windows.Forms.Timer reveal = new() { Interval = 16 };
    private readonly Chime chime = new();
    private ChoiceRoll? roll;
    private bool arabic = true, soundOn = true;
    private float scale, originX, originY;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Match Game { get; private set; } = new();

    public MainForm()
    {
        InitializeComponent();
        language = Add("Language", new(808, 23, 82, 42));
        sound = Add("Sound", new(902, 23, 42, 42));
        moves = Enum.GetValues<Move>().Select(move =>
        {
            var card = Add(move.ToString(), default, move);
            card.MouseEnter += (_, _) => PreviewMove(move);
            card.Enter += (_, _) => PreviewMove(move);
            card.Click += (_, _) => Play(move);
            return card;
        }).ToArray();
        replay = Add("Replay", default);
        replay.Visible = false;
        replay.Click += (_, _) => ResetGame();
        language.Click += (_, _) => { arabic = !arabic; RefreshLabels(); };
        sound.Click += (_, _) => { soundOn = !soundOn; RefreshLabels(); if (soundOn) chime.Play(Outcome.Draw); };
        reveal.Tick += RevealTick;
        PreviewMove(preview);
        RefreshLabels();
        SizeChanged += (_, _) => PositionControls();
        Shown += (_, _) => { PositionControls(); moves[0].Focus(); };
        FormClosed += (_, _) => reveal.Stop();
    }
    protected override void OnLoad(EventArgs e)
    {
        if (StartPosition == FormStartPosition.CenterScreen)
        {
            Rectangle work = Screen.FromControl(this).WorkingArea;
            float ratio = Math.Min(DeviceDpi / 96f, Math.Min((work.Width - 40) / (float)BoardWidth, (work.Height - 70) / (float)BoardHeight));
            ClientSize = new Size((int)(BoardWidth * ratio), (int)(BoardHeight * ratio));
            Location = new Point(work.Left + (work.Width - Width) / 2, work.Top + (work.Height - Height) / 2);
        }
        base.OnLoad(e);
    }

    GameButton Add(string name, RectangleF bounds, Move? move = null)
    {
        var button = new GameButton { Name = name, DesignBounds = bounds, Choice = move, TabIndex = Controls.Count };
        Controls.Add(button);
        return button;
    }

    string T(string ar, string en) => arabic ? ar : en;
    string TitleFor(Move move) => move switch
    {
        Trio.Move.Rock => T("حجر", "Rock"),
        Trio.Move.Paper => T("ورقة", "Paper"),
        _ => T("مقص", "Scissors")
    };
    string WinnerText(Outcome result, bool final = false) => result switch
    {
        Outcome.Player => final ? T("فزت بالمباراة!", "You won the match!") : T("فزت بالجولة", "You won"),
        Outcome.Computer => final ? T("فاز الحاسوب بالمباراة", "Computer wins the match") : T("فاز الحاسوب", "Computer won"),
        _ => final ? T("انتهت المباراة بالتعادل", "Match drawn") : T("تعادل", "Draw")
    };
    void RefreshLabels()
    {
        Text = "TRIO  |  " + T("حجر ورقة مقص", "Rock Paper Scissors");
        language.AccessibleName = language.Text = T("English", "العربية");
        sound.SoundOn = soundOn;
        sound.AccessibleName = soundOn ? T("كتم الصوت", "Mute") : T("تشغيل الصوت", "Unmute");
        sound.Invalidate();
        foreach (var b in moves)
        {
            var move = b.Choice!.Value;
            b.Text = b.AccessibleName = TitleFor(move);
            float offset = ((int)move - 2) * (arabic ? -116 : 116);
            b.DesignBounds = new(PlayerX + offset - 55, DuelTop + 309, 110, 92);
        }
        replay.DesignBounds = new(PlayerX - 124, DuelTop + 323, 248, 62);
        replay.Text = replay.AccessibleName = T("العب مجددًا", "Play again");
        PositionControls();
        UpdateStatus();
    }

    void PositionControls()
    {
        scale = Math.Min(ClientSize.Width / (float)BoardWidth, ClientSize.Height / (float)BoardHeight);
        originX = (ClientSize.Width - BoardWidth * scale) / 2;
        originY = (ClientSize.Height - BoardHeight * scale) / 2;
        SuspendLayout();
        foreach (GameButton b in Controls)
        {
            RectangleF r = b.DesignBounds;
            b.Bounds = Rectangle.Round(new RectangleF(originX + r.X * scale, originY + r.Y * scale, r.Width * scale, r.Height * scale));
        }
        ResumeLayout(false);
        Invalidate(true);
    }

    void Play(Move move)
    {
        if (roll != null || Game.Winner != null) return;
        PreviewMove(move);
        roll = new ChoiceRoll(move);
        foreach (var b in moves) b.Enabled = false;
        reveal.Start();
        UpdateStatus();
    }

    void RevealTick(object? sender, EventArgs args)
    {
        if (roll == null) return;
        bool alreadyStopped = roll.Stopped;
        roll.Advance();
        if (!alreadyStopped && roll.Stopped)
        {
            var last = Game.Play(roll.Player, roll.Current);
            if (soundOn) chime.Play(Game.Winner ?? last.Result);
            UpdateStatus();
        }
        if (!roll.Finished)
        {
            Invalidate();
            return;
        }
        reveal.Stop();
        Move player = roll.Player;
        roll = null;
        foreach (var b in moves) b.Visible = b.Enabled = Game.Winner == null;
        replay.Visible = Game.Winner != null;
        if (replay.Visible) replay.Focus();
        else moves[(int)player - 1].Focus();
        UpdateStatus();
    }

    void UpdateStatus()
    {
        if (roll is { Stopped: false }) AccessibleDescription = TitleFor(roll.Player) + " · " + Choosing;
        else if (Game.Rounds.Count > 0)
        {
            var last = Game.Rounds[^1];
            AccessibleDescription = $"{TitleFor(last.Player)} / {TitleFor(last.Computer)} — " +
                (Game.Winner is Outcome winner ? WinnerText(winner, true) : WinnerText(last.Result)) +
                $" ({Game.Wins} - {Game.Losses})";
        }
        else AccessibleDescription = T("اختر حركتك", "Choose your move");
        AccessibilityNotifyClients(AccessibleEvents.DescriptionChange, -1);
        Invalidate(true);
    }
    void ResetGame()
    {
        Game = new();
        PreviewMove(Trio.Move.Rock);
        replay.Visible = false;
        foreach (var b in moves) b.Enabled = b.Visible = true;
        moves[0].Focus();
        UpdateStatus();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        int n = keyData switch
        {
            Keys.D1 or Keys.NumPad1 => 1,
            Keys.D2 or Keys.NumPad2 => 2,
            Keys.D3 or Keys.NumPad3 => 3,
            _ => 0
        };
        if (n == 0) return base.ProcessCmdKey(ref msg, keyData);
        // Bit 30 is set on repeated WM_KEYDOWN messages while the key is held.
        if ((msg.LParam.ToInt64() & (1L << 30)) == 0) Play((Move)n);
        return true;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (scale <= 0) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.TranslateTransform(originX, originY);
        g.ScaleTransform(scale, scale);
        DrawHeader(g);
        g.TranslateTransform(0, DuelTop);
        DrawDuel(g);
        DrawHistory(g, Game.Rounds.Count);
    }

    void DrawHistory(Graphics g, int count)
    {
        g.Label(T("سجل الجولات", "Round history"), arabic ? 883 : 120, 446, 17, Muted);
        g.Line(C(0x2A344B), 1, new(arabic ? 56 : 204, 448), new(arabic ? 796 : 944, 448));
        for (int i = 0; i < 3; i++)
        {
            float x = 56 + (arabic ? 2 - i : i) * 302;
            g.Tile(new(x, 473, 284, 78), 17, C(0x171E31), C(0x2B354C));
            g.Label($"0{i + 1}", x + (arabic ? 253 : 31), 511, 16, Muted);
            if (i >= count)
            {
                g.Label("—", x + 142, 510, 23, C(0x62708E));
                continue;
            }
            var round = Game.Rounds[i];
            g.DrawMove(arabic ? round.Computer : round.Player, x + 80, 511, .275f);
            g.DrawMove(arabic ? round.Player : round.Computer, x + 204, 511, .275f);
            g.Label(round.Result switch
            {
                Outcome.Player => T("فوز", "WIN"),
                Outcome.Computer => T("خسارة", "LOSS"),
                _ => T("تعادل", "DRAW")
            }, x + 142, 510, 16, Tone(round.Result));
        }
    }
}
