using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Testing;
using Moq;
using Match = CheckTheGreat.Domain.Matches.Match;

namespace CheckTheGreat.Application.Test;

public class MatchFacadeTests
{
    [Fact]
    public void PlayHumanMove_WhenMoveIsIllegal_ThrowsArgumentException()
    {
        var initialState = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 7, PieceType.King, Side.Black)
            .Build();

        var moveDto = new MoveDto(new SquareDto(4, 0), new SquareDto(4, 5));

        var rules = new Mock<IGameRulesFacade>();
        rules.Setup(r => r.GetOutcome(initialState)).Returns(MatchOutcome.Ongoing);
        rules.Setup(r => r.GetLegalMovesFrom(initialState, new Square(4, 0))).Returns([]);

        var facade = CreateFacade(initialState, rules.Object, Mock.Of<IMoveSelector>());

        Assert.Throws<ArgumentException>(() => facade.PlayHumanMove(moveDto));
        rules.Verify(r => r.Execute(It.IsAny<GameState>(), It.IsAny<Move>()), Times.Never);
    }

    [Fact]
    public void PlayHumanMove_WhenCpuTurn_ThrowsInvalidOperationException()
    {
        var initialState = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 7, PieceType.King, Side.Black)
            .WithSideToMove(Side.Black)
            .Build();

        var rules = new Mock<IGameRulesFacade>();
        rules.Setup(r => r.GetOutcome(initialState)).Returns(MatchOutcome.Ongoing);

        var facade = CreateFacade(initialState, rules.Object, Mock.Of<IMoveSelector>());

        Assert.Throws<InvalidOperationException>(() =>
            facade.PlayHumanMove(new MoveDto(new SquareDto(4, 7), new SquareDto(4, 6))));
    }

    [Fact]
    public void PlayHumanMove_WhenGameIsOver_ThrowsInvalidOperationException()
    {
        var initialState = new GameStateBuilder().Build();
        var rules = new Mock<IGameRulesFacade>();
        rules.Setup(r => r.GetOutcome(initialState)).Returns(MatchOutcome.Draw(OutcomeReason.Stalemate));

        var facade = CreateFacade(initialState, rules.Object, Mock.Of<IMoveSelector>());

        Assert.Throws<InvalidOperationException>(() =>
            facade.PlayHumanMove(new MoveDto(new SquareDto(0, 0), new SquareDto(0, 1))));
    }

    [Fact]
    public void PlayHumanMove_WithPromotionChoice_ResolvesMatchingPromotionMove()
    {
        var initialState = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 7, PieceType.King, Side.Black)
            .WithPiece(0, 6, PieceType.Pawn, Side.White, hasMoved: true)
            .Build();

        var facade = CreateFacade(initialState, new GameRulesFacade(), Mock.Of<IMoveSelector>());
        var promotionMove = new MoveDto(new SquareDto(0, 6), new SquareDto(0, 7), MoveKind.Promotion, PieceType.Knight);

        var result = facade.PlayHumanMove(promotionMove);

        Assert.Equal(PieceType.Knight, result.StateAfter.Pieces[new SquareDto(0, 7)].Type);
        Assert.True(result.Kind.HasFlag(MoveKind.Promotion));
        Assert.Contains(result.Changes, c => c.Kind == BoardChangeKind.Promoted && c.NewType == PieceType.Knight);
        Assert.Equal(2, facade.GetHistory().Count);
    }

    [Fact]
    public async Task PlayCpuMoveAsync_ExecutesSelectedMoveAndAppendsStateToMatch()
    {
        var initialState = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 7, PieceType.King, Side.Black)
            .WithSideToMove(Side.Black)
            .Build();

        var move = new Move(new Square(4, 7), new Square(4, 6), MoveMode.MoveOrCapture);
        var stateAfter = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 6, PieceType.King, Side.Black, hasMoved: true)
            .WithSideToMove(Side.White)
            .WithMovesCount(1)
            .WithLastMove(move)
            .Build();

        var movingPiece = initialState.PieceAt(new Square(4, 7))!;
        var changes = new[] { new BoardChange(BoardChangeKind.Moved, movingPiece.Id, move.From, move.To) };
        var moveResult = new MoveResult(stateAfter, move, movingPiece, null, changes);

        var rules = new Mock<IGameRulesFacade>();
        rules.Setup(r => r.GetOutcome(initialState)).Returns(MatchOutcome.Ongoing);
        rules.Setup(r => r.IsLegal(initialState, move)).Returns(true);
        rules.Setup(r => r.Execute(initialState, move)).Returns(moveResult);
        rules.Setup(r => r.GetOutcome(stateAfter)).Returns(MatchOutcome.Ongoing);
        rules.Setup(r => r.IsInCheck(stateAfter, Side.White)).Returns(false);

        var cpuAi = new Mock<IMoveSelector>();
        cpuAi.Setup(a => a.ChooseMove(initialState, It.IsAny<SearchOptions>(), It.IsAny<CancellationToken>()))
            .Returns(new SearchResult(move, 0f, 1, 10));

        var match = new Match(initialState);
        var settings = new MatchSettings(ControllerType.Human, ControllerType.Cpu);
        var facade = new MatchFacade(match, rules.Object, settings, Mock.Of<IMoveSelector>(), cpuAi.Object);

        var turn = await facade.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 1));

        Assert.Equal(new SquareDto(4, 7), turn.Move.From);
        Assert.Equal(new SquareDto(4, 6), turn.Move.To);
        Assert.Equal(2, match.GameStates.Count);
        Assert.Equal(Side.White, turn.Status.SideToMove);
        Assert.Equal(ControllerType.Human, turn.Status.Controller);
    }

    [Fact]
    public async Task PlayCpuMoveAsync_WhenHumanTurn_ThrowsInvalidOperationException()
    {
        var initialState = new GameStateBuilder().WithSideToMove(Side.White).Build();
        var rules = new Mock<IGameRulesFacade>();
        rules.Setup(r => r.GetOutcome(initialState)).Returns(MatchOutcome.Ongoing);

        var facade = CreateFacade(initialState, rules.Object, Mock.Of<IMoveSelector>());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            facade.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 1)));
    }

    [Fact]
    public void GetLegalMovesFrom_MapsDomainMovesToDtos()
    {
        var initialState = new GameStateBuilder()
            .WithPiece(4, 1, PieceType.Pawn, Side.White)
            .Build();

        var facade = CreateFacade(initialState, new GameRulesFacade(), Mock.Of<IMoveSelector>());
        var moves = facade.GetLegalMovesFrom(new SquareDto(4, 1));

        Assert.Equal(2, moves.Count);
        Assert.Contains(moves, m => m.To == new SquareDto(4, 2));
        Assert.Contains(moves, m => m.To == new SquareDto(4, 3) && m.Kind.HasFlag(MoveKind.DoubleStep));
    }

    private static MatchFacade CreateFacade(GameState initialState, IGameRulesFacade rules, IMoveSelector ai)
    {
        var settings = new MatchSettings(ControllerType.Human, ControllerType.Cpu);
        return new MatchFacade(initialState, rules, settings, ai, ai);
    }
}
