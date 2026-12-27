using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules.Outcome;

public sealed class MoveLimitRule : IDrawRule
{
    private readonly int _maxMovesCount;

    public MoveLimitRule(int maxMovesCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxMovesCount, 1);
        _maxMovesCount = maxMovesCount;
    }

    public OutcomeReason Reason => OutcomeReason.MoveLimit;

    public bool IsDraw(GameState state, IReadOnlyList<Move> legalMoves) => state.MovesCount >= _maxMovesCount;
}
