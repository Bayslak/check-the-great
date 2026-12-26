using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

/// <summary>
/// Generates pseudo-legal moves: piece patterns, special moves and promotion variants.
/// </summary>
public interface IMoveGenerator
{
    IReadOnlyList<Move> GetMoves(GameState state);

    IReadOnlyList<Move> GetMovesFrom(GameState state, Square from);
}
