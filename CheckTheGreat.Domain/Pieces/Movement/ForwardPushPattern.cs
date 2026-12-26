using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces.Movement;

/// <summary>
/// Forward move onto empty squares only. Adds the double step when the piece has
/// <see cref="PieceAbility.DoubleStep"/> and has not moved yet.
/// </summary>
public sealed record ForwardPushPattern : IMovePattern
{
    public IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece)
    {
        var forward = piece.Owner.Forward();
        var single = from.Offset(0, forward);

        if (!state.IsEmpty(single))
            yield break;

        yield return new Move(from, single, MoveMode.MoveOnly);

        if (!piece.Has(PieceAbility.DoubleStep) || piece.HasMoved)
            yield break;

        var dbl = single.Offset(0, forward);

        if (state.IsEmpty(dbl))
            yield return new Move(from, dbl, MoveMode.MoveOnly, MoveKind.DoubleStep);
    }

    public IEnumerable<Square> GetAttackedSquares(GameState state, Square from, Piece piece) => [];
}
