using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Pieces.Movement;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class ForwardPushPatternTests
{
    private readonly ForwardPushPattern _pattern = new();

    [Fact]
    public void GetMoves_BlockedIntermediateSquare_DoesNotAllowDoubleStep()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 1, PieceType.Pawn, Side.White)
            .WithPiece(4, 2, PieceType.Knight, Side.Black)
            .Build();

        var from = new Square(4, 1);
        var moves = _pattern.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Empty(moves);
    }

    [Fact]
    public void GetMoves_UnmovedPawnWithClearPath_GeneratesSingleAndDoubleStep()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 1, PieceType.Pawn, Side.White)
            .Build();

        var from = new Square(4, 1);
        var moves = _pattern.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Equal(2, moves.Count);
        Assert.Contains(moves, m => m.To == new Square(4, 2) && m.Kind == MoveKind.Normal);
        Assert.Contains(moves, m => m.To == new Square(4, 3) && m.Is(MoveKind.DoubleStep));
    }

    [Fact]
    public void GetMoves_AlreadyMovedPawn_GeneratesOnlySingleStep()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 2, PieceType.Pawn, Side.White, hasMoved: true)
            .Build();

        var from = new Square(4, 2);
        var moves = _pattern.GetMoves(state, from, state.PieceAt(from)!).ToList();

        var move = Assert.Single(moves);
        Assert.Equal(new Square(4, 3), move.To);
        Assert.Equal(MoveKind.Normal, move.Kind);
    }

    [Fact]
    public void GetMoves_BlackPawn_MovesDownward()
    {
        var state = new GameStateBuilder()
            .WithPiece(3, 6, PieceType.Pawn, Side.Black)
            .WithSideToMove(Side.Black)
            .Build();

        var from = new Square(3, 6);
        var moves = _pattern.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Contains(moves, m => m.To == new Square(3, 5));
        Assert.Contains(moves, m => m.To == new Square(3, 4) && m.Is(MoveKind.DoubleStep));
    }

    [Fact]
    public void GetAttackedSquares_AlwaysReturnsEmpty()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 1, PieceType.Pawn, Side.White)
            .Build();

        var from = new Square(4, 1);

        Assert.Empty(_pattern.GetAttackedSquares(state, from, state.PieceAt(from)!));
    }
}
