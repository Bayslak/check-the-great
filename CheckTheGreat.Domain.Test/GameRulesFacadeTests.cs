using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class GameRulesFacadeTests
{
    private readonly GameRulesFacade _rules = new();

    [Fact]
    public void GetLegalMovesFrom_PinnedPiece_CannotExposeKingToCheck()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White)
            .WithPiece(4, 1, PieceType.Rook, Side.White)
            .WithPiece(4, 7, PieceType.Rook, Side.Black)
            .Build();

        var rookMoves = _rules.GetLegalMovesFrom(state, new Square(4, 1));

        Assert.All(rookMoves, m => Assert.Equal(4, m.To.X));
        Assert.DoesNotContain(rookMoves, m => m.To.X != 4);
    }

    [Fact]
    public void GetOutcome_BackRankCheckmate_ReturnsCheckmateForWhite()
    {
        var state = new GameStateBuilder()
            .WithPiece(7, 7, PieceType.King, Side.Black)
            .WithPiece(6, 5, PieceType.King, Side.White)
            .WithPiece(0, 7, PieceType.Rook, Side.White)
            .WithPiece(0, 6, PieceType.Rook, Side.White)
            .WithSideToMove(Side.Black)
            .Build();

        var outcome = _rules.GetOutcome(state);

        Assert.True(outcome.IsOver);
        Assert.Equal(Side.White, outcome.Winner);
        Assert.Equal(OutcomeReason.Checkmate, outcome.Reason);
    }

    [Fact]
    public void GetOutcome_StalematePosition_ReturnsStalemateDraw()
    {
        var state = new GameStateBuilder()
            .WithPiece(7, 7, PieceType.King, Side.Black)
            .WithPiece(5, 6, PieceType.Queen, Side.White)
            .WithPiece(6, 5, PieceType.King, Side.White)
            .WithSideToMove(Side.Black)
            .Build();

        var outcome = _rules.GetOutcome(state);

        Assert.True(outcome.IsDraw);
        Assert.Equal(OutcomeReason.Stalemate, outcome.Reason);
    }
}
