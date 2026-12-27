using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules.Outcome;

public sealed class OutcomeEvaluator(IAttackDetector attacks, IReadOnlyList<IDrawRule> drawRules) : IOutcomeEvaluator
{
    public MatchOutcome Evaluate(GameState state, IReadOnlyList<Move> legalMoves)
    {
        if (legalMoves.Count == 0 && attacks.IsInCheck(state, state.SideToMove))
            return MatchOutcome.Win(state.SideToMove.Opponent(), OutcomeReason.Checkmate);

        var drawRule = drawRules.FirstOrDefault(rule => rule.IsDraw(state, legalMoves));

        return drawRule is null ? MatchOutcome.Ongoing : MatchOutcome.Draw(drawRule.Reason);
    }
}
