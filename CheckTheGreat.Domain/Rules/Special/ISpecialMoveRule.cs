using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules.Special;

/// <summary>
/// A move that piece patterns cannot express alone. It both generates its moves and applies their side effects.
/// </summary>
public interface ISpecialMoveRule
{
    MoveKind Kind { get; }

    IEnumerable<Move> GetMoves(GameState state, Square from, Piece piece);

    /// <summary>
    /// Called after the moving piece has already been relocated to <see cref="Move.To"/>.
    /// </summary>
    void Apply(MoveExecutionContext context, Move move);
}
