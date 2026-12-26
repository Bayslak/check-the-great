using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Domain.Rules.Outcome;
using CheckTheGreat.Testing;
using Moq;

namespace CheckTheGreat.Domain.Test;

public class OutcomeEvaluatorTests
{
    [Fact]
    public void Evaluate_NoLegalMovesAndInCheck_ReturnsCheckmateForOpponent()
    {
        var state = new GameStateBuilder().WithSideToMove(Side.Black).Build();
        var attacks = new Mock<IAttackDetector>();
        attacks.Setup(a => a.IsInCheck(state, Side.Black)).Returns(true);

        var evaluator = new OutcomeEvaluator(attacks.Object, [new StalemateRule()]);
        var outcome = evaluator.Evaluate(state, []);

        Assert.True(outcome.IsOver);
        Assert.Equal(Side.White, outcome.Winner);
        Assert.Equal(OutcomeReason.Checkmate, outcome.Reason);
    }

    [Fact]
    public void Evaluate_NoLegalMovesAndNotInCheck_ReturnsStalemate()
    {
        var state = new GameStateBuilder().WithSideToMove(Side.Black).Build();
        var attacks = new Mock<IAttackDetector>();
        attacks.Setup(a => a.IsInCheck(state, Side.Black)).Returns(false);

        var evaluator = new OutcomeEvaluator(attacks.Object, [new StalemateRule()]);
        var outcome = evaluator.Evaluate(state, []);

        Assert.True(outcome.IsDraw);
        Assert.Equal(OutcomeReason.Stalemate, outcome.Reason);
    }

    [Fact]
    public void Evaluate_MoveLimitReached_ReturnsMoveLimitDraw()
    {
        var state = new GameStateBuilder().WithMovesCount(10).Build();
        var move = new Move(new Square(0, 0), new Square(0, 1), MoveMode.MoveOrCapture);

        var evaluator = new OutcomeEvaluator(Mock.Of<IAttackDetector>(), [new StalemateRule(), new MoveLimitRule(10)]);
        var outcome = evaluator.Evaluate(state, [move]);

        Assert.True(outcome.IsDraw);
        Assert.Equal(OutcomeReason.MoveLimit, outcome.Reason);
    }
}
