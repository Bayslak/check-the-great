using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class AttackDetectorTests
{
    private readonly AttackDetector _detector = new();

    [Fact]
    public void IsAttacked_PawnAttacksDiagonallyButNotForward()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 3, PieceType.Pawn, Side.White)
            .Build();

        Assert.True(_detector.IsAttacked(state, new Square(3, 4), Side.White));
        Assert.True(_detector.IsAttacked(state, new Square(5, 4), Side.White));
        Assert.False(_detector.IsAttacked(state, new Square(4, 4), Side.White));
    }

    [Fact]
    public void IsInCheck_WithMultipleRoyalPieces_ReturnsTrueIfAnyRoyalIsAttacked()
    {
        var state = new GameStateBuilder()
            .WithPiece(0, 0, PieceType.King, Side.White, id: 1)
            .WithPiece(4, 4, PieceType.King, Side.White, id: 2)
            .WithPiece(4, 7, PieceType.Rook, Side.Black, id: 3)
            .Build();

        Assert.True(_detector.IsInCheck(state, Side.White));
    }

    [Fact]
    public void IsInCheck_WhenBlockingPieceShieldsKing_ReturnsFalse()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 3, PieceType.Pawn, Side.White)
            .WithPiece(4, 7, PieceType.Rook, Side.Black)
            .Build();

        Assert.False(_detector.IsInCheck(state, Side.White));
    }
}
