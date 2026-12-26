using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules;

public sealed class AttackDetector : IAttackDetector
{
    public bool IsAttacked(GameState state, Square square, Side by) =>
        state.PiecesOf(by).Any(entry => entry.Value.Patterns
            .Any(pattern => pattern.GetAttackedSquares(state, entry.Key, entry.Value).Contains(square)));

    public bool IsInCheck(GameState state, Side side) =>
        state.PiecesOf(side)
            .Where(entry => entry.Value.Has(PieceAbility.Royal))
            .Any(entry => IsAttacked(state, entry.Key, side.Opponent()));
}
