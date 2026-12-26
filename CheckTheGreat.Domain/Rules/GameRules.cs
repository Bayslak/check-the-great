using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

[Obsolete(LegacyApi.Message)]
public sealed class GameRules(RuleSet ruleSet) : IGameRulesFacade
{
    private readonly GameRulesFacade _facade = new(ruleSet);

    public GameRules(int maxMovesCount = 200) : this(RuleSet.Standard(maxMovesCount))
    {
    }

    public IReadOnlyList<Move> GetLegalMoves(GameState state) => _facade.GetLegalMoves(state);

    public IReadOnlyList<Move> GetLegalMovesFrom(GameState state, Square from) => _facade.GetLegalMovesFrom(state, from);

    public bool IsLegal(GameState state, Move move) => _facade.IsLegal(state, move);

    public MoveResult Execute(GameState state, Move move) => _facade.Execute(state, move);

    public MatchOutcome GetOutcome(GameState state) => _facade.GetOutcome(state);

    public MatchOutcome GetOutcome(GameState state, IReadOnlyList<Move> legalMoves) => _facade.GetOutcome(state, legalMoves);

    public bool IsInCheck(GameState state, Side side) => _facade.IsInCheck(state, side);
}
