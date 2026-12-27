using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules.Outcome;

public interface IOutcomeEvaluator
{
    MatchOutcome Evaluate(GameState state, IReadOnlyList<Move> legalMoves);
}
