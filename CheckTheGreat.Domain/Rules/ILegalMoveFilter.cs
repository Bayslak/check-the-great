using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

/// <summary>
/// Removes the moves that would leave a royal piece of the moving side in check.
/// </summary>
public interface ILegalMoveFilter
{
    IReadOnlyList<Move> Filter(GameState state, IEnumerable<Move> candidates);
}
