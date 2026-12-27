using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules.Special;

public sealed class PromotionRule(IPieceFactory factory, IReadOnlyList<PieceType>? options = null) : IPromotionRule
{
    public static readonly IReadOnlyList<PieceType> DefaultOptions =
        [PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight];

    private readonly IReadOnlyList<PieceType> _options = options ?? DefaultOptions;

    public IEnumerable<Move> Expand(GameState state, Piece piece, Move move)
    {
        if (!piece.Has(PieceAbility.CanPromote) || !state.Board.IsPromotionSquare(move.To, piece.Owner))
            return [move];

        return _options.Select(type => move with { Kind = move.Kind | MoveKind.Promotion, Promotion = type });
    }

    public Piece Promote(Piece piece, PieceType type) =>
        factory.Create(type, piece.Id, piece.Owner) with { HasMoved = true };
}
