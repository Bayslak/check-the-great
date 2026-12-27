using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Domain.Rules.Special;
using CheckTheGreat.Testing;
using Moq;

namespace CheckTheGreat.Domain.Test;

public class CastlingRuleTests
{
    [Fact]
    public void GetMoves_WhenCrossedSquareIsAttacked_DeniesCastling()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(7, 0, PieceType.Rook, Side.White)
            .Build();

        var attacks = new Mock<IAttackDetector>();
        attacks.Setup(a => a.IsAttacked(state, new Square(5, 0), Side.Black)).Returns(true);

        var rule = new CastlingRule(attacks.Object);
        var from = new Square(4, 0);
        var moves = rule.GetMoves(state, from, state.PieceAt(from)!).ToList();

        Assert.Empty(moves);
    }

    [Fact]
    public void GetMoves_WhenKingIsInCheck_DeniesCastling()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(7, 0, PieceType.Rook, Side.White)
            .Build();

        var attacks = new Mock<IAttackDetector>();
        attacks.Setup(a => a.IsAttacked(state, new Square(4, 0), Side.Black)).Returns(true);

        var rule = new CastlingRule(attacks.Object);
        var moves = rule.GetMoves(state, new Square(4, 0), state.PieceAt(new Square(4, 0))!).ToList();

        Assert.Empty(moves);
    }

    [Fact]
    public void GetMoves_WhenKingOrRookHasMoved_DeniesCastling()
    {
        var kingMoved = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White, hasMoved: true)
            .WithPiece(7, 0, PieceType.Rook, Side.White)
            .Build();

        var rookMoved = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(7, 0, PieceType.Rook, Side.White, hasMoved: true)
            .Build();

        var rule = new CastlingRule(Mock.Of<IAttackDetector>());

        Assert.Empty(rule.GetMoves(kingMoved, new Square(4, 0), kingMoved.PieceAt(new Square(4, 0))!));
        Assert.Empty(rule.GetMoves(rookMoved, new Square(4, 0), rookMoved.PieceAt(new Square(4, 0))!));
    }

    [Fact]
    public void GetMoves_WhenBothSidesAreClearAndSafe_GeneratesKingsideAndQueensideCastling()
    {
        var state = new GameStateBuilder()
            .WithPiece(0, 0, PieceType.Rook, Side.White)
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(7, 0, PieceType.Rook, Side.White)
            .Build();

        var rule = new CastlingRule(Mock.Of<IAttackDetector>());
        var moves = rule.GetMoves(state, new Square(4, 0), state.PieceAt(new Square(4, 0))!).ToList();

        Assert.Equal(2, moves.Count);
        Assert.Contains(moves, m => m.To == new Square(6, 0) && m.Is(MoveKind.Castling));
        Assert.Contains(moves, m => m.To == new Square(2, 0) && m.Is(MoveKind.Castling));
    }

    [Fact]
    public void GetMoves_WhenPathIsBlocked_DeniesCastling()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(5, 0, PieceType.Bishop, Side.White)
            .WithPiece(7, 0, PieceType.Rook, Side.White)
            .Build();

        var rule = new CastlingRule(Mock.Of<IAttackDetector>());
        var moves = rule.GetMoves(state, new Square(4, 0), state.PieceAt(new Square(4, 0))!).ToList();

        Assert.Empty(moves);
    }
}
