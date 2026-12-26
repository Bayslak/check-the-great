using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces.Movement;

public sealed record LeapPattern(IReadOnlyList<(int X, int Y)> Offsets) : IMovePattern
{
    public IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece) =>
        PatternMoveHelper.MoveOrCapture(state, from, piece, GetAttackedSquares(state, from, piece));

    public IEnumerable<Square> GetAttackedSquares(GameState state, Square from, Piece piece) =>
        Offsets
            .Select(o => from.Offset(o.X, o.Y))
            .Where(state.Board.Contains);
}
