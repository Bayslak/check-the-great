using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules.Special;

/// <summary>
/// An EnPassantCapturer captures an adjacent EnPassantTarget that just made a double step,
/// landing on the square it skipped.
/// </summary>
public sealed class EnPassantRule : ISpecialMoveRule
{
    public MoveKind Kind => MoveKind.EnPassant;

    public IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece)
    {
        if (!piece.Has(PieceAbility.EnPassantCapturer))
            yield break;

        if (state.LastMove is not { } last || !last.Is(MoveKind.DoubleStep))
            yield break;

        if (state.PieceAt(last.To) is not { } target
            || target.Owner == piece.Owner
            || !target.Has(PieceAbility.EnPassantTarget))
            yield break;

        if (last.To.Y != from.Y || Math.Abs(last.To.X - from.X) != 1)
            yield break;

        var skipped = new Square((last.From.X + last.To.X) / 2, (last.From.Y + last.To.Y) / 2);

        if (skipped.Y != from.Y + piece.Owner.Forward() || !state.IsEmpty(skipped))
            yield break;

        yield return new Move(from, skipped, MoveMode.CaptureOnly, MoveKind.Capture | MoveKind.EnPassant);
    }

    public void Apply(MoveExecutionContext context, Move move)
    {
        var last = context.Before.LastMove
                   ?? throw new InvalidOperationException("En passant requires a previous move.");

        context.Capture(last.To);
    }
}
