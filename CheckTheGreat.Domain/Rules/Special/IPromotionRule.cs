using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules.Special;

public interface IPromotionRule
{
    /// <summary>
    /// Returns the move unchanged, or one variant per promotion option when the piece reaches a promotion square.
    /// </summary>
    IEnumerable<Move> Expand(GameState state, Piece piece, Move move);

    Piece Promote(Piece piece, PieceType type);
}
