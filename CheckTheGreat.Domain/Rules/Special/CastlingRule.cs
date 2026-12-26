using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules.Special;

/// <summary>
/// An unmoved CanCastle piece moves two squares towards an unmoved CastlingPartner on the same row;
/// the partner lands on the square the castler crossed.
/// </summary>
public sealed class CastlingRule(IAttackDetector attackDetector) : ISpecialMoveRule
{
    private const int MinPartnerDistance = 3;

    public MoveKind Kind => MoveKind.Castling;

    public IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece)
    {
        if (!piece.Has(PieceAbility.CanCastle) || piece.HasMoved)
            yield break;

        var opponent = piece.Owner.Opponent();

        if (attackDetector.IsAttacked(state, from, opponent))
            yield break;

        foreach (var direction in new[] { -1, 1 })
        {
            if (FindPartner(state, from, direction) is not { } partnerSquare)
                continue;

            var partner = state.PieceAt(partnerSquare)!;

            if (partner.Owner != piece.Owner || !partner.Has(PieceAbility.CastlingPartner) || partner.HasMoved)
                continue;

            if (Math.Abs(partnerSquare.X - from.X) < MinPartnerDistance)
                continue;

            var crossed = from.Offset(direction, 0);
            var destination = from.Offset(2 * direction, 0);

            if (attackDetector.IsAttacked(state, crossed, opponent) || attackDetector.IsAttacked(state, destination, opponent))
                continue;

            yield return new Move(from, destination, MoveMode.MoveOnly, MoveKind.Castling);
        }
    }

    public void Apply(MoveExecutionContext context, Move move)
    {
        var direction = Math.Sign(move.To.X - move.From.X);
        var partnerSquare = FindPartner(context.Before, move.From, direction)
                            ?? throw new InvalidOperationException("Castling partner not found.");

        context.Relocate(partnerSquare, move.From.Offset(direction, 0));
    }

    private static Square? FindPartner(GameState state, Square from, int direction)
    {
        var square = from.Offset(direction, 0);

        while (state.Board.Contains(square))
        {
            if (state.PieceAt(square) is not null)
                return square;

            square = square.Offset(direction, 0);
        }

        return null;
    }
}
