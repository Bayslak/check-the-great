using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

public sealed class GameRulesFacade(RuleSet ruleSet) : IGameRulesFacade
{
    public GameRulesFacade(int maxMovesCount = 200) : this(RuleSet.Standard(maxMovesCount))
    {
    }

    public IReadOnlyList<Move> GetLegalMoves(GameState state) =>
        ruleSet.LegalFilter.Filter(state, ruleSet.Generator.GetMoves(state));

    public IReadOnlyList<Move> GetLegalMovesFrom(GameState state, Square from) =>
        ruleSet.LegalFilter.Filter(state, ruleSet.Generator.GetMovesFrom(state, from));

    public bool IsLegal(GameState state, Move move) => GetLegalMovesFrom(state, move.From).Contains(move);

    public MoveResult Execute(GameState state, Move move) => ruleSet.Executor.Execute(state, move);

    public MatchOutcome GetOutcome(GameState state) => GetOutcome(state, GetLegalMoves(state));

    public MatchOutcome GetOutcome(GameState state, IReadOnlyList<Move> legalMoves) =>
        ruleSet.Outcome.Evaluate(state, legalMoves);

    public bool IsInCheck(GameState state, Side side) => ruleSet.Attacks.IsInCheck(state, side);
}
