using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules.Outcome;

/// <summary>
/// Must be evaluated after checkmate: no legal moves while not in check.
/// </summary>
public sealed class StalemateRule : IDrawRule
{
    public OutcomeReason Reason => OutcomeReason.Stalemate;

    public bool IsDraw(GameState state, IReadOnlyList<Move> legalMoves) => legalMoves.Count == 0;
}
