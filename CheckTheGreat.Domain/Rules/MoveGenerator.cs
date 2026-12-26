using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules.Special;

namespace CheckTheGreat.Domain.Rules;

public sealed class MoveGenerator(IReadOnlyList<ISpecialMoveRule> specialRules, IPromotionRule promotion) : IMoveGenerator
{
    public IReadOnlyList<Move> GetMoves(GameState state) =>
        state.PiecesOf(state.SideToMove)
            .SelectMany(entry => GetMovesFrom(state, entry.Key))
            .ToArray();

    public IReadOnlyList<Move> GetMovesFrom(GameState state, Square from)
    {
        if (state.PieceAt(from) is not { } piece || piece.Owner != state.SideToMove)
            return [];

        var patternMoves = piece.Patterns.SelectMany(pattern => pattern.GetMoves(state, from, piece));
        var specialMoves = specialRules.SelectMany(rule => rule.GetMoves(state, from, piece));

        return patternMoves
            .Concat(specialMoves)
            .SelectMany(move => promotion.Expand(state, piece, move))
            .ToArray();
    }
}
