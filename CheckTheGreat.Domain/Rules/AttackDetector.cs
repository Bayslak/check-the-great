using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules;

public sealed class AttackDetector : IAttackDetector
{
    public bool IsAttacked(GameState state, Square square, Side by)
    {
        foreach (var (from, piece) in state.PieceMap)
        {
            if (piece.Owner != by)
                continue;

            var patterns = piece.Patterns;
            for (var i = 0; i < patterns.Count; i++)
            {
                foreach (var attacked in patterns[i].GetAttackedSquares(state, from, piece))
                {
                    if (attacked == square)
                        return true;
                }
            }
        }

        return false;
    }

    public bool IsInCheck(GameState state, Side side)
    {
        var opponent = side.Opponent();

        foreach (var (square, piece) in state.PieceMap)
        {
            if (piece.Owner == side && piece.Has(PieceAbility.Royal) && IsAttacked(state, square, opponent))
                return true;
        }

        return false;
    }
}
