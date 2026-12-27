using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules.Special;

namespace CheckTheGreat.Domain.Rules;

public sealed class MoveExecutor(IReadOnlyList<ISpecialMoveRule> specialRules, IPromotionRule promotion) : IMoveExecutor
{
    public MoveResult Execute(GameState state, Move move)
    {
        var movingPiece = state.PieceAt(move.From)
                          ?? throw new InvalidOperationException("No piece at the starting square.");

        var context = new MoveExecutionContext(state);

        if (context.PieceAt(move.To) is not null)
            context.Capture(move.To);

        context.Relocate(move.From, move.To);

        for (var i = 0; i < specialRules.Count; i++)
        {
            var rule = specialRules[i];
            if (move.Is(rule.Kind))
                rule.Apply(context, move);
        }

        if (move.Promotion is { } promotionType)
            context.Replace(move.To, promotion.Promote(movingPiece, promotionType));

        var stateAfter = new GameState(
            state.Board,
            context.PieceMap,
            state.SideToMove.Opponent(),
            state.MovesCount + 1,
            move);

        return new MoveResult(stateAfter, move, movingPiece, context.FirstCaptured, context.Changes);
    }
}
