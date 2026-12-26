using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

public sealed class LegalMoveFilter(IMoveExecutor executor, IAttackDetector attackDetector) : ILegalMoveFilter
{
    public IReadOnlyList<Move> Filter(GameState state, IEnumerable<Move> candidates) =>
        candidates
            .Where(move => !attackDetector.IsInCheck(executor.Execute(state, move).StateAfter, state.SideToMove))
            .ToArray();
}
