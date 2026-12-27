using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces.Movement;

public interface IMovePattern
{
    /// <summary>
    /// Pseudo-legal moves: they may still leave a royal piece in check.
    /// </summary>
    IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece);

    /// <summary>
    /// Squares this pattern threatens, regardless of whether they are empty.
    /// </summary>
    IEnumerable<Square> GetAttackedSquares(GameState state, Square from, Piece piece);
}
