namespace Trio;

// The outcome is sampled once. Animation speed, paint events, and the player's
// move never influence the computer's choice.
internal sealed class ChoiceRoll
{
    private static readonly int[] stops = [0, 160, 315, 475, 650, 840, 1060, 1320, 1660];
    private readonly Move[] sequence = new Move[stops.Length];
    private readonly long started = Environment.TickCount64;
    private long? landed;
    private int index;

    public Move Player { get; }
    public Move Current => sequence[index];
    public Move Next => sequence[Math.Min(index + 1, sequence.Length - 1)];
    public float Slide { get; private set; }
    public bool Stopped => landed.HasValue;
    public float Progress { get; private set; }
    public float Bounce { get; private set; }
    public bool Finished { get; private set; }

    public ChoiceRoll(Move player)
    {
        Player = player;
        sequence[^1] = (Move)Random.Shared.Next(1, 4);
        // All three pictures appear at least once before the last spin.
        sequence[0] = Move.Rock;
        sequence[1] = Move.Paper;
        sequence[2] = Move.Scissors;
        Random.Shared.Shuffle(sequence.AsSpan(0, 3));
        for (int i = 3; i < sequence.Length - 1; i++)
        {
            Move candidate;
            do candidate = (Move)Random.Shared.Next(1, 4);
            while (candidate == sequence[i - 1] || (i == sequence.Length - 2 && candidate == sequence[^1]));
            sequence[i] = candidate;
        }
    }

    public void Advance()
    {
        long now = Environment.TickCount64;
        if (landed is long end)
        {
            float t = Math.Min(1f, (now - end) / 290f);
            Bounce = MathF.Sin(MathF.PI * t) * (1 - t);
            Finished = now - end >= 1050;
            return;
        }

        long elapsed = now - started;
        Progress = Math.Min(1f, elapsed / (float)stops[^1]);
        while (index < stops.Length - 1 && elapsed >= stops[index + 1]) index++;
        if (index == stops.Length - 1)
        {
            landed = now;
            Slide = 0;
            return;
        }
        // Pause on each image, then smoothly move the next one into the frame.
        float step = (elapsed - stops[index]) / (float)(stops[index + 1] - stops[index]);
        float u = Math.Clamp((step - .42f) / .58f, 0, 1);
        Slide = u * u * (3 - 2 * u);
    }
}
