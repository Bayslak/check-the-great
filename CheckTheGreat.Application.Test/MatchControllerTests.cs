using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Testing;
using Moq;

namespace CheckTheGreat.Application.Test;

#pragma warning disable CS0618
public class MatchControllerTests
{
    [Fact]
    public void GetCandidateMoves_OnPromotionSquare_DeduplicatesAndPrefersQueen()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White, id: 1)
            .WithPiece(4, 7, PieceType.King, Side.Black, id: 2)
            .WithPiece(0, 6, PieceType.Pawn, Side.White, hasMoved: true, id: 3)
            .Build();

        var settings = new MatchSettings(ControllerType.Human, ControllerType.Cpu);
        var controller = new MatchController(state, new GameRulesFacade(), settings, Mock.Of<IMoveSelector>(), Mock.Of<IMoveSelector>());

        var moves = controller.GetCandidateMoves(state, new Square(0, 6), pieceId: 3);

        var move = Assert.Single(moves);
        Assert.Equal(new Square(0, 7), move.To);
        Assert.Equal(PieceType.Queen, move.Promotion);
    }

    [Fact]
    public void GetOutcome_MapsWinnerToHumanOrComputerWin()
    {
        var state = new GameStateBuilder().Build();
        var rules = new Mock<IGameRulesFacade>();
        rules.Setup(r => r.GetOutcome(state)).Returns(MatchOutcome.Win(Side.Black, OutcomeReason.Checkmate));

        var settings = new MatchSettings(ControllerType.Human, ControllerType.Cpu);
        var controller = new MatchController(state, rules.Object, settings, Mock.Of<IMoveSelector>(), Mock.Of<IMoveSelector>());

        Assert.Equal(GameOutcome.ComputerWin, controller.GetOutcome());
    }
}
#pragma warning restore CS0618
