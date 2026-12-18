namespace Trio;

public enum Move { Rock = 1, Paper, Scissors }
public enum Outcome { Draw, Player, Computer }
public record Round(Move Player, Move Computer, Outcome Result);

public sealed class Match
{
    public const int Length = 3;
    private readonly List<Round> rounds = new(Length);
    public IReadOnlyList<Round> Rounds => rounds.AsReadOnly();
    public int Wins => rounds.Count(r => r.Result == Outcome.Player);
    public int Losses => rounds.Count(r => r.Result == Outcome.Computer);
    public int Draws => rounds.Count - Wins - Losses;
    public Outcome? Winner => rounds.Count < Length ? null :
        Wins == Losses ? Outcome.Draw : Wins > Losses ? Outcome.Player : Outcome.Computer;

    public Round Play(Move player, Move computer)
    {
        if (Winner != null) throw new InvalidOperationException("Match complete.");
        if (!Enum.IsDefined(player)) throw new ArgumentOutOfRangeException(nameof(player));
        if (!Enum.IsDefined(computer)) throw new ArgumentOutOfRangeException(nameof(computer));

        Outcome result = (player, computer) switch
        {
            _ when player == computer => Outcome.Draw,
            (Move.Rock, Move.Scissors) or (Move.Paper, Move.Rock) or
                (Move.Scissors, Move.Paper) => Outcome.Player,
            _ => Outcome.Computer
        };
        var round = new Round(player, computer, result);
        rounds.Add(round);
        return round;
    }
}
