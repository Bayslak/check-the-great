using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

public interface IAttackDetector
{
    bool IsAttacked(GameState state, Square square, Side by);

    /// <summary>
    /// True when at least one royal piece of the given side is attacked.
    /// </summary>
    bool IsInCheck(GameState state, Side side);
}
