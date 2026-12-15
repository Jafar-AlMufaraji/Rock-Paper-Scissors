using Trio;

internal static class WindowChecks
{
    public static void Run(string? output)
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        using var form = new MainForm { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-12000, -12000) };
        form.Show();
        Application.DoEvents();

        Button Get(string name) => form.Controls.Find(name, true).OfType<Button>().SingleOrDefault()
            ?? throw new Exception($"Button missing: {name}");
        void Click(string name) { Get(name).PerformClick(); Application.DoEvents(); }
        void WaitFor(Func<bool> condition)
        {
            long until = Environment.TickCount64 + 5500;
            while (!condition() && Environment.TickCount64 < until)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            if (!condition()) throw new Exception("Interface didn't advance");
        }
        (int left, int right) Snapshot(string file)
        {
            using var bmp = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bmp, new Rectangle(Point.Empty, form.Size));
            if (output != null)
            {
                Directory.CreateDirectory(output);
                bmp.Save(Path.Combine(output, file + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            }
            Point client = form.PointToScreen(Point.Empty) - new Size(form.Location);
            float scale = Math.Min(form.ClientSize.Width / 1000f, form.ClientSize.Height / 764f);
            float x0 = client.X + (form.ClientSize.Width - 1000 * scale) / 2;
            float y0 = client.Y + (form.ClientSize.Height - 764 * scale) / 2;
            int Pixel(int x, int y) => bmp.GetPixel((int)(x0 + x * scale), (int)(y0 + y * scale)).ToArgb() & 0xffffff;
            if (Pixel(65, 44) != 0x46E9C0 || Pixel(78, 44) != 0xFFCC62 || Pixel(91, 44) != 0xFF786E)
                throw new Exception("Missing three-stripe TRIO logo");
            bool arabic = Get("Rock").Left > Get("Scissors").Left;
            for (int i = 0; i < form.Game.Rounds.Count; i++)
            {
                int expected = form.Game.Rounds[i].Result switch
                {
                    Outcome.Player => 0x46E9C0,
                    Outcome.Computer => 0xFF786E,
                    _ => 0xFFCC62
                };
                int center = 500 + (arabic ? 1 - i : i - 1) * 40;
                if (Pixel(center, 149) != expected)
                    throw new Exception($"Scoreboard marker for round {i + 1} does not reflect the result");
            }

            // Compare the central areas of the two move illustrations, away from the labels.
            int Sample(int center)
            {
                var hash = new HashCode();
                for (int y = 374; y < 449; y += 4)
                    for (int x = center - 50; x < center + 50; x += 4)
                        hash.Add(Pixel(x, y));
                return hash.ToHashCode();
            }
            return (Sample(245), Sample(755));
        }
        if (Get("Rock").AccessibleName != "حجر") throw new Exception("Arabic missing");
        void CheckControls(bool arabic, bool enabled)
        {
            Button[] choices = [Get("Rock"), Get("Paper"), Get("Scissors")];
            int middle = form.ClientSize.Width / 2;
            foreach (var b in choices)
            {
                if (!b.Visible || b.Enabled != enabled || (arabic ? b.Left <= middle : b.Right >= middle))
                    throw new Exception("All three moves must stay on the player's side throughout the round");
                if (b.Width < 62 || b.Height < 48 || !form.ClientRectangle.Contains(b.Bounds) ||
                    choices.Any(other => other != b && b.Bounds.IntersectsWith(other.Bounds)))
                    throw new Exception("Move targets too small, overlapping or clipped");
            }
            if ((choices[0].Left > choices[2].Left) != arabic) throw new Exception("Incorrect reading order");
        }
        CheckControls(true, true);
        var initialBounds = Get("Rock").Bounds;
        var ready = Snapshot("start");
        Get("Scissors").Focus();
        Application.DoEvents();
        var preview = Snapshot("preview-scissors");
        if (preview.right == ready.right || preview.left != ready.left || form.Game.Rounds.Count != 0)
            throw new Exception("Focus should preview a move on the player's side without committing");
        Click("Sound");
        Click("Rock");
        Click("Paper");
        CheckControls(true, false);
        if (form.Game.Rounds.Count != 0 || Get("Rock").Bounds != initialBounds)
            throw new Exception("Round recorded or choices moved before the computer stopped");
        var first = Snapshot("choosing");
        long start = Environment.TickCount64;
        WaitFor(() => Environment.TickCount64 - start >= 355);
        var later = Snapshot("rolling");
        if (first.left == later.left || first.right != later.right)
            throw new Exception("Only the computer's illustration should change in Arabic");
        Click("Language");
        if (form.Game.Rounds.Count != 0 || Get("Paper").Enabled)
            throw new Exception("Language change interrupted the roll");
        CheckControls(false, false);
        Snapshot("choosing-en");
        Click("Language");
        WaitFor(() => form.Game.Rounds.Count == 1);
        if (Get("Paper").Enabled || Get("Replay").Visible)
            throw new Exception("No pause to see the two final choices");
        Snapshot("revealed");
        WaitFor(() => Get("Paper").Enabled);
        if (form.Game.Rounds.Count != 1 || form.Game.Rounds[0].Player != Move.Rock)
            throw new Exception("Double input while revealing");
        Click("Language");
        if (Get("Rock").AccessibleName != "Rock" || form.Game.Rounds.Count != 1)
            throw new Exception("Language switch reset progress");
        CheckControls(false, true);
        Snapshot("round");
        Click("Paper");
        WaitFor(() => Get("Scissors").Enabled);
        Click("Scissors");
        WaitFor(() => form.Game.Winner != null);
        if (Get("Replay").Visible) throw new Exception("Last reveal skipped");
        Snapshot("revealed-en");
        WaitFor(() => Get("Replay").Visible);
        if (form.Game.Winner == null || Get("Rock").Visible) throw new Exception("Missing final result");
        Click("Language");
        if (Get("Replay").Left < form.ClientSize.Width / 2)
            throw new Exception("Replay should stay in the player card");
        Snapshot("final");
        Click("Replay");
        if (form.Game.Rounds.Count != 0 || !Get("Rock").Visible) throw new Exception("Replay failed");
        form.Size = form.MinimumSize;
        Application.DoEvents();
        CheckControls(true, true);
        Snapshot("small");
        foreach (var (key, choice) in new[] { (Keys.D1, Move.Rock), (Keys.NumPad2, Move.Paper), (Keys.D3, Move.Scissors) })
        {
            Message press = Message.Create(form.Handle, 0x0100, (IntPtr)key, (IntPtr)1);
            int initial = form.Game.Rounds.Count;
            if (!form.PreProcessMessage(ref press) || form.Game.Rounds.Count != initial)
                throw new Exception("Keyboard skipped computer animation");
            Message extra = Message.Create(form.Handle, 0x0100, (IntPtr)Keys.D2, (IntPtr)1);
            form.PreProcessMessage(ref extra);
            WaitFor(() => Get("Rock").Enabled || Get("Replay").Visible);
            if (form.Game.Rounds.Count != initial + 1 || form.Game.Rounds[^1].Player != choice)
                throw new Exception($"Key mapping or input lock failed for {key}");
            int before = form.Game.Rounds.Count;
            Message held = Message.Create(form.Handle, 0x0100, (IntPtr)key, (IntPtr)0x40000001);
            form.PreProcessMessage(ref held);
            if (form.Game.Rounds.Count != before) throw new Exception("Held key consumed another round");
        }
        Console.WriteLine("Window and keyboard checks passed.");
    }
}
