using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules.Special;

namespace CheckTheGreat.Domain.Rules;

public sealed class MoveExecutor(IReadOnlyList<ISpecialMoveRule> specialRules, IPromotionRule promotion) : IMoveExecutor
{
    public MoveResult Execute(GameState state, Move move)
    {
        var movingPiece = state.PieceAt(move.From)
                          ?? throw new InvalidOperationException("No piece at the starting square.");

        var execution = new MoveExecution(state);

        if (execution.PieceAt(move.To) is not null)
            execution.Capture(move.To);

        execution.Relocate(move.From, move.To);

        foreach (var rule in specialRules.Where(rule => move.Is(rule.Kind)))
            rule.Apply(execution, move);

        if (move.Promotion is { } promotionType)
            execution.Replace(move.To, promotion.Promote(movingPiece, promotionType));

        var stateAfter = new GameState(
            state.Board,
            execution.Pieces,
            state.SideToMove.Opponent(),
            state.MovesCount + 1,
            move);

        return new MoveResult(stateAfter, move, movingPiece, execution.FirstCaptured, execution.Changes);
    }
}
