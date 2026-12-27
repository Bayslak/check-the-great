using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Pieces.Movement;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class MovementPatternsTests
{
    [Fact]
    public void ForwardDiagonalCapturePattern_CapturesEnemyAndAttacksEmptyDiagonals()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 3, PieceType.Pawn, Side.White)
            .WithPiece(3, 4, PieceType.Pawn, Side.Black)
            .WithPiece(5, 4, PieceType.Pawn, Side.White)
            .Build();

        var pattern = new ForwardDiagonalCapturePattern();
        var from = new Square(4, 3);
        var pawn = state.PieceAt(from)!;

        var moves = pattern.GetMoves(state, from, pawn).ToList();
        var move = Assert.Single(moves);
        Assert.Equal(new Square(3, 4), move.To);
        Assert.True(move.Is(MoveKind.Capture));

        var attacked = pattern.GetAttackedSquares(state, from, pawn).ToList();
        Assert.Equal(2, attacked.Count);
        Assert.Contains(new Square(3, 4), attacked);
        Assert.Contains(new Square(5, 4), attacked);
    }

    [Fact]
    public void SlidePattern_StopsAtPiecesHolesAndMaxRange()
    {
        var state = new GameStateBuilder()
            .WithBoard(8, 8, holes: [new Square(4, 6)])
            .WithPiece(4, 4, PieceType.Rook, Side.White)
            .WithPiece(6, 4, PieceType.Pawn, Side.White)
            .WithPiece(2, 4, PieceType.Pawn, Side.Black)
            .Build();

        var pattern = new SlidePattern(StandardPieceFactory.Orthogonal);
        var from = new Square(4, 4);
        var moves = pattern.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Contains(moves, m => m.To == new Square(4, 5));
        Assert.DoesNotContain(moves, m => m.To == new Square(4, 6));
        Assert.DoesNotContain(moves, m => m.To == new Square(4, 7));

        Assert.Contains(moves, m => m.To == new Square(5, 4));
        Assert.DoesNotContain(moves, m => m.To == new Square(6, 4));

        Assert.Contains(moves, m => m.To == new Square(2, 4) && m.Is(MoveKind.Capture));
        Assert.DoesNotContain(moves, m => m.To == new Square(1, 4));
    }

    [Fact]
    public void SlidePattern_RejectsZeroDirectionOrInvalidMaxRange()
    {
        Assert.Throws<ArgumentException>(() => new SlidePattern([(0, 0)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlidePattern([(1, 0)], maxRange: 0));
    }

    [Fact]
    public void LeapPattern_JumpsOverPiecesAndCapturesEnemiesOnly()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 4, PieceType.Knight, Side.White)
            .WithPiece(4, 5, PieceType.Pawn, Side.White)
            .WithPiece(5, 6, PieceType.Pawn, Side.Black)
            .WithPiece(3, 6, PieceType.Pawn, Side.White)
            .Build();

        var pattern = new LeapPattern(StandardPieceFactory.KnightJumps);
        var from = new Square(4, 4);
        var moves = pattern.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Contains(moves, m => m.To == new Square(5, 6) && m.Is(MoveKind.Capture));
        Assert.DoesNotContain(moves, m => m.To == new Square(3, 6));
        Assert.Equal(7, moves.Count);
    }
}
