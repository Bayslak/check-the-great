using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules.Special;

namespace CheckTheGreat.Domain.Rules;

public sealed class MoveGenerator(IReadOnlyList<ISpecialMoveRule> specialRules, IPromotionRule promotion) : IMoveGenerator
{
    public IReadOnlyList<Move> GetMoves(GameState state)
    {
        var moves = new List<Move>(32);

        foreach (var (from, piece) in state.PieceMap)
        {
            if (piece.Owner == state.SideToMove)
                CollectMovesFrom(state, from, piece, moves);
        }

        return moves;
    }

    public IReadOnlyList<Move> GetMovesFrom(GameState state, Square from)
    {
        if (state.PieceAt(from) is not { } piece || piece.Owner != state.SideToMove)
            return [];

        var moves = new List<Move>(16);
        CollectMovesFrom(state, from, piece, moves);
        return moves;
    }

    private void CollectMovesFrom(GameState state, Square from, Pieces.Piece piece, List<Move> target)
    {
        var patterns = piece.Patterns;
        for (var i = 0; i < patterns.Count; i++)
        {
            foreach (var move in patterns[i].GetMoves(state, from, piece))
                AddExpanded(state, piece, move, target);
        }

        for (var i = 0; i < specialRules.Count; i++)
        {
            foreach (var move in specialRules[i].GetMoves(state, from, piece))
                AddExpanded(state, piece, move, target);
        }
    }

    private void AddExpanded(GameState state, Pieces.Piece piece, Move move, List<Move> target)
    {
        foreach (var expanded in promotion.Expand(state, piece, move))
            target.Add(expanded);
    }
}
