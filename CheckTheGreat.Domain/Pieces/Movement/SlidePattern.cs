using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces.Movement;

public sealed record SlidePattern : IMovePattern
{
    public IReadOnlyList<(int X, int Y)> Directions { get; }
    public int? MaxRange { get; }

    public SlidePattern(IReadOnlyList<(int X, int Y)> directions, int? maxRange = null)
    {
        ArgumentNullException.ThrowIfNull(directions);

        if (directions.Any(d => d is (0, 0)))
            throw new ArgumentException("Slide directions cannot contain (0, 0).", nameof(directions));

        if (maxRange is < 1)
            throw new ArgumentOutOfRangeException(nameof(maxRange), "MaxRange must be at least 1.");

        Directions = directions;
        MaxRange = maxRange;
    }

    public IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece) =>
        PatternMoveHelper.MoveOrCapture(state, from, piece, GetAttackedSquares(state, from, piece));

    public IEnumerable<Square> GetAttackedSquares(GameState state, Square from, Piece piece)
    {
        foreach (var (dx, dy) in Directions)
        {
            var target = from.Offset(dx, dy);

            for (var step = 1; (MaxRange is null || step <= MaxRange) && state.Board.Contains(target); step++)
            {
                yield return target;

                if (state.PieceAt(target) is not null)
                    break;

                target = target.Offset(dx, dy);
            }
        }
    }
}
