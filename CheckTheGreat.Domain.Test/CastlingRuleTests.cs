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
    public void GetMoves_WhenPathIsClearAndSafe_GeneratesCastlingMove()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(7, 0, PieceType.Rook, Side.White)
            .Build();

        var attacks = new Mock<IAttackDetector>();
        var rule = new CastlingRule(attacks.Object);

        var from = new Square(4, 0);
        var moves = rule.GetMoves(state, from, state.PieceAt(from)!).ToList();

        var move = Assert.Single(moves);
        Assert.Equal(new Square(6, 0), move.To);
        Assert.True(move.Is(MoveKind.Castling));
    }
}
