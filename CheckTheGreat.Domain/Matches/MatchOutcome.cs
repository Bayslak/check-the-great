namespace CheckTheGreat.Domain.Matches;

public enum OutcomeReason
{
    None,
    Checkmate,
    Stalemate,
    MoveLimit
}

public sealed record MatchOutcome(bool IsOver, Side? Winner, OutcomeReason Reason)
{
    public static readonly MatchOutcome Ongoing = new(false, null, OutcomeReason.None);

    public bool IsDraw => IsOver && Winner is null;

    public static MatchOutcome Win(Side winner, OutcomeReason reason) => new(true, winner, reason);

    public static MatchOutcome Draw(OutcomeReason reason) => new(true, null, reason);
}
