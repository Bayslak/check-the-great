using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Rules;

/// <summary>
/// Executes a move without validating it. Used both to apply real moves and to emulate them during search.
/// </summary>
public interface IMoveExecutor
{
    MoveResult Execute(GameState state, Move move);
}
