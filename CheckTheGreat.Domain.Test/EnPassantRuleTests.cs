using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules.Special;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class EnPassantRuleTests
{
    private readonly EnPassantRule _rule = new();

    [Fact]
    public void GetMoves_AfterAdjacentEnemyDoubleStep_GeneratesEnPassantCapture()
    {
        var enemyDoubleStep = new Move(new Square(3, 6), new Square(3, 4), MoveMode.MoveOnly, MoveKind.DoubleStep);
        var state = new GameStateBuilder()
            .WithPiece(4, 4, PieceType.Pawn, Side.White, hasMoved: true)
            .WithPiece(3, 4, PieceType.Pawn, Side.Black, hasMoved: true)
            .WithLastMove(enemyDoubleStep)
            .Build();

        var from = new Square(4, 4);
        var moves = _rule.GetMoves(state, from, state.PieceAt(from)!).ToList();

        var move = Assert.Single(moves);
        Assert.Equal(new Square(3, 5), move.To);
        Assert.True(move.Is(MoveKind.EnPassant | MoveKind.Capture));
    }

    [Fact]
    public void GetMoves_WhenLastMoveWasNotDoubleStep_ReturnsEmpty()
    {
        var singleStep = new Move(new Square(3, 5), new Square(3, 4), MoveMode.MoveOnly);
        var state = new GameStateBuilder()
            .WithPiece(4, 4, PieceType.Pawn, Side.White, hasMoved: true)
            .WithPiece(3, 4, PieceType.Pawn, Side.Black, hasMoved: true)
            .WithLastMove(singleStep)
            .Build();

        var from = new Square(4, 4);
        var moves = _rule.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Empty(moves);
    }

    [Fact]
    public void GetMoves_WhenTargetLacksEnPassantTargetAbility_ReturnsEmpty()
    {
        var enemyDoubleStep = new Move(new Square(3, 6), new Square(3, 4), MoveMode.MoveOnly, MoveKind.DoubleStep);
        var customEnemy = new StandardPieceFactory().Create(PieceType.Pawn, id: 2, Side.Black) with
        {
            Abilities = PieceAbility.None,
            HasMoved = true
        };

        var state = new GameStateBuilder()
            .WithPiece(4, 4, PieceType.Pawn, Side.White, hasMoved: true, id: 1)
            .WithPiece(new Square(3, 4), customEnemy)
            .WithLastMove(enemyDoubleStep)
            .Build();

        var moves = _rule.GetMoves(state, new Square(4, 4), state.PieceAt(new Square(4, 4))!).ToList();

        Assert.Empty(moves);
    }
}
