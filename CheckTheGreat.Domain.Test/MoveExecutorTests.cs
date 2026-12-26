using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Domain.Rules.Special;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class MoveExecutorTests
{
    private static MoveExecutor CreateExecutor()
    {
        var attacks = new AttackDetector();
        var promotion = new PromotionRule(new StandardPieceFactory());
        ISpecialMoveRule[] specialRules = [new CastlingRule(attacks), new EnPassantRule()];
        return new MoveExecutor(specialRules, promotion);
    }

    [Fact]
    public void Execute_Castling_MovesBothKingAndRookAndRecordsTwoChanges()
    {
        var state = new GameStateBuilder()
            .WithPiece(4, 0, PieceType.King, Side.White, id: 1)
            .WithPiece(7, 0, PieceType.Rook, Side.White, id: 2)
            .Build();

        var castling = new Move(new Square(4, 0), new Square(6, 0), MoveMode.MoveOnly, MoveKind.Castling);
        var result = CreateExecutor().Execute(state, castling);

        Assert.Equal(PieceType.King, result.StateAfter.PieceAt(new Square(6, 0))?.Type);
        Assert.Equal(PieceType.Rook, result.StateAfter.PieceAt(new Square(5, 0))?.Type);
        Assert.True(result.StateAfter.PieceAt(new Square(6, 0))!.HasMoved);
        Assert.True(result.StateAfter.PieceAt(new Square(5, 0))!.HasMoved);
        Assert.False(state.PieceAt(new Square(4, 0))!.HasMoved);

        Assert.Equal(2, result.Changes.Count);
        Assert.Equal(new BoardChange(BoardChangeKind.Moved, 1, new Square(4, 0), new Square(6, 0)), result.Changes[0]);
        Assert.Equal(new BoardChange(BoardChangeKind.Moved, 2, new Square(7, 0), new Square(5, 0)), result.Changes[1]);
    }

    [Fact]
    public void Execute_EnPassant_RemovesEnemyPawnFromItsSquareAndMovesAttacker()
    {
        var enemyDoubleStep = new Move(new Square(3, 6), new Square(3, 4), MoveMode.MoveOnly, MoveKind.DoubleStep);
        var state = new GameStateBuilder()
            .WithPiece(4, 4, PieceType.Pawn, Side.White, hasMoved: true, id: 1)
            .WithPiece(3, 4, PieceType.Pawn, Side.Black, hasMoved: true, id: 2)
            .WithLastMove(enemyDoubleStep)
            .Build();

        var enPassant = new Move(new Square(4, 4), new Square(3, 5), MoveMode.CaptureOnly, MoveKind.Capture | MoveKind.EnPassant);
        var result = CreateExecutor().Execute(state, enPassant);

        Assert.Null(result.StateAfter.PieceAt(new Square(3, 4)));
        Assert.Equal(1, result.StateAfter.PieceAt(new Square(3, 5))?.Id);
        Assert.Equal(2, result.CapturedPiece?.Id);
        Assert.Contains(result.Changes, c => c == new BoardChange(BoardChangeKind.Captured, 2, new Square(3, 4), new Square(3, 4)));
    }

    [Fact]
    public void Execute_Promotion_ReplacesPieceKeepingIdAndRecordsPromotedChange()
    {
        var state = new GameStateBuilder()
            .WithPiece(0, 6, PieceType.Pawn, Side.White, hasMoved: true, id: 10)
            .Build();

        var promotion = new Move(new Square(0, 6), new Square(0, 7), MoveMode.MoveOnly, MoveKind.Promotion, PieceType.Queen);
        var result = CreateExecutor().Execute(state, promotion);

        var promoted = result.StateAfter.PieceAt(new Square(0, 7));
        Assert.NotNull(promoted);
        Assert.Equal(10, promoted.Id);
        Assert.Equal(PieceType.Queen, promoted.Type);
        Assert.Contains(result.Changes, c => c == new BoardChange(BoardChangeKind.Promoted, 10, new Square(0, 7), new Square(0, 7), PieceType.Queen));
    }
}
