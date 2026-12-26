using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces.Movement;

/// <summary>
/// Forward-diagonal captures. En passant is handled by EnPassantRule.
/// </summary>
public sealed record ForwardDiagonalCapturePattern : IMovePattern
{
    public IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece) =>
        GetAttackedSquares(state, from, piece)
            .Where(target => state.PieceAt(target) is { } occupant && occupant.Owner != piece.Owner)
            .Select(target => new Move(from, target, MoveMode.CaptureOnly, MoveKind.Capture));

    public IEnumerable<Square> GetAttackedSquares(GameState state, Square from, Piece piece)
    {
        var forward = piece.Owner.Forward();

        return new[] { from.Offset(-1, forward), from.Offset(1, forward) }
            .Where(state.Board.Contains);
    }
}
