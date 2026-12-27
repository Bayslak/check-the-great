using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.AI.Evaluation;

public interface IEvaluator
{
    /// <summary>
    /// Evaluates a non-conclusive position from the point of view of <see cref="GameState.SideToMove"/>:
    /// positive means the side to move has the advantage. Must return a finite value.
    /// </summary>
    float Evaluate(GameState state);
}
