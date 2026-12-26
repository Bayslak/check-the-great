using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class MatchTests
{
    [Fact]
    public void Constructor_SetsInitialStateAsCurrent()
    {
        var initial = new GameStateBuilder().Build();
        var match = new Match(initial);

        Assert.Same(initial, match.CurrentGameState);
        Assert.Single(match.GameStates);
    }

    [Fact]
    public void AddGameState_WithValidNextState_AppendsAndUpdatesCurrent()
    {
        var initial = new GameStateBuilder().WithSideToMove(Side.White).Build();
        var move = new Move(new Square(0, 1), new Square(0, 2), MoveMode.MoveOnly);
        var next = new GameStateBuilder().WithSideToMove(Side.Black).WithMovesCount(1).WithLastMove(move).Build();

        var match = new Match(initial);
        match.AddGameState(next);

        Assert.Same(next, match.CurrentGameState);
        Assert.Equal(2, match.GameStates.Count);
    }

    [Fact]
    public void AddGameState_WithoutLastMove_ThrowsArgumentException()
    {
        var initial = new GameStateBuilder().WithSideToMove(Side.White).Build();
        var next = new GameStateBuilder().WithSideToMove(Side.Black).Build();
        var match = new Match(initial);

        Assert.Throws<ArgumentException>(() => match.AddGameState(next));
    }

    [Fact]
    public void AddGameState_WithSameSideToMove_ThrowsArgumentException()
    {
        var initial = new GameStateBuilder().WithSideToMove(Side.White).Build();
        var move = new Move(new Square(0, 1), new Square(0, 2), MoveMode.MoveOnly);
        var next = new GameStateBuilder().WithSideToMove(Side.White).WithLastMove(move).Build();
        var match = new Match(initial);

        Assert.Throws<ArgumentException>(() => match.AddGameState(next));
    }

    [Fact]
    public void GameState_DuplicatePieceIds_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new GameStateBuilder()
            .WithPiece(0, 0, PieceType.King, Side.White, id: 1)
            .WithPiece(7, 7, PieceType.King, Side.Black, id: 1)
            .Build());
    }

    [Fact]
    public void GameState_PieceOnHole_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new GameStateBuilder()
            .WithBoard(4, 4, holes: [new Square(1, 1)])
            .WithPiece(1, 1, PieceType.King, Side.White)
            .Build());
    }
}
