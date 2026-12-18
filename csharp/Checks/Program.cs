using Trio;
using static Trio.Move;
using static Trio.Outcome;

internal static class Program
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    [STAThread]
    static void Main(string[] args)
    {
        // All nine results are independent fixtures from the original game.
        (Move player, Move cpu, Outcome result)[] cases =
        [
            (Rock, Rock, Draw), (Rock, Paper, Computer), (Rock, Scissors, Player),
            (Paper, Rock, Player), (Paper, Paper, Draw), (Paper, Scissors, Computer),
            (Scissors, Rock, Computer), (Scissors, Paper, Player), (Scissors, Scissors, Draw)
        ];
        int tested = 0;
        foreach (var a in cases)
            foreach (var b in cases)
                foreach (var c in cases)
                {
                    Match game = new();
                    foreach (var step in new[] { a, b, c })
                    {
                        Check(game.Winner == null, "Ended before the third round");
                        Round actual = game.Play(step.player, step.cpu);
                        Check(actual == new Round(step.player, step.cpu, step.result), $"Wrong result for {step}");
                        Check(game.Rounds[^1] == actual, "History lost a round");
                    }
                    Outcome[] scores = [a.result, b.result, c.result];
                    int w = scores.Count(s => s == Player), l = scores.Count(s => s == Computer);
                    Check(game.Wins == w && game.Losses == l && game.Draws == 3 - w - l, "Wrong totals");
                    Check(game.Winner == (w == l ? Draw : w > l ? Player : Computer), "Wrong winner");
                    try { game.Play(Rock, Rock); throw new Exception("Accepted fourth move"); }
                    catch (InvalidOperationException) { }
                    Check(game.Rounds.Count == 3, "Wrong number of rounds");
                    tested++;
                }
        Match fresh = new();
        try { fresh.Play((Move)0, Paper); throw new Exception("Invalid input accepted"); }
        catch (ArgumentOutOfRangeException) { }
        Check(fresh.Rounds.Count == 0, "Invalid input recorded");
        Console.WriteLine($"Passed {tested} complete matches and input checks.");
        WindowChecks.Run(args.FirstOrDefault());
    }
}
