using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

public interface IGameRulesFacade
{
    IReadOnlyList<Move> GetLegalMoves(GameState state);

    IReadOnlyList<Move> GetLegalMovesFrom(GameState state, Square from);

    bool IsLegal(GameState state, Move move);

    /// <summary>
    /// Executes the move without validating it. Callers must check <see cref="IsLegal"/> first.
    /// </summary>
    MoveResult Execute(GameState state, Move move);

    MatchOutcome GetOutcome(GameState state);

    /// <summary>
    /// Avoids recomputing legal moves when the caller already has them.
    /// </summary>
    MatchOutcome GetOutcome(GameState state, IReadOnlyList<Move> legalMoves);

    bool IsInCheck(GameState state, Side side);
}
