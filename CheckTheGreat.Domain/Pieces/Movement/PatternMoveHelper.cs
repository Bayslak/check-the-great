using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces.Movement;

internal static class PatternMoveHelper
{
    public static IEnumerable<Move> MoveOrCapture(GameState state, Square from, Piece piece, IEnumerable<Square> targets)
    {
        foreach (var target in targets)
        {
            var occupant = state.PieceAt(target);

            if (occupant is null)
                yield return new Move(from, target, MoveMode.MoveOrCapture);
            else if (occupant.Owner != piece.Owner)
                yield return new Move(from, target, MoveMode.MoveOrCapture, MoveKind.Capture);
        }
    }
}
