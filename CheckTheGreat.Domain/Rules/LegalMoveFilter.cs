using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

public sealed class LegalMoveFilter(IMoveExecutor executor, IAttackDetector attacks) : ILegalMoveFilter
{
    public IReadOnlyList<Move> Filter(GameState state, IEnumerable<Move> candidates)
    {
        var legal = new List<Move>();
        var side = state.SideToMove;

        foreach (var move in candidates)
        {
            var after = executor.Execute(state, move).StateAfter;
            if (!attacks.IsInCheck(after, side))
                legal.Add(move);
        }

        return legal;
    }
}
