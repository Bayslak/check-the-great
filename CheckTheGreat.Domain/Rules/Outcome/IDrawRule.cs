using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules.Outcome;

public interface IDrawRule
{
    OutcomeReason Reason { get; }

    bool IsDraw(GameState state, IReadOnlyList<Move> legalMoves);
}
