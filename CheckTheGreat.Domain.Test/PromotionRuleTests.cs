using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules.Special;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Domain.Test;

public class PromotionRuleTests
{
    private readonly PromotionRule _rule = new(new StandardPieceFactory());

    [Fact]
    public void Expand_OnPromotionSquare_CreatesOneMovePerOptionPreservingCaptureFlag()
    {
        var state = new GameStateBuilder()
            .WithPiece(0, 6, PieceType.Pawn, Side.White, hasMoved: true)
            .WithPiece(1, 7, PieceType.Rook, Side.Black)
            .Build();

        var pawn = state.PieceAt(new Square(0, 6))!;
        var capture = new Move(new Square(0, 6), new Square(1, 7), MoveMode.CaptureOnly, MoveKind.Capture);

        var expanded = _rule.Expand(state, pawn, capture).ToList();

        Assert.Equal(4, expanded.Count);
        Assert.All(expanded, m => Assert.True(m.Is(MoveKind.Capture | MoveKind.Promotion)));
        Assert.Equal(
            [PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight],
            expanded.Select(m => m.Promotion!.Value));
    }

    [Fact]
    public void Expand_OffPromotionSquare_ReturnsMoveUnchanged()
    {
        var state = new GameStateBuilder()
            .WithPiece(0, 5, PieceType.Pawn, Side.White, hasMoved: true)
            .Build();

        var pawn = state.PieceAt(new Square(0, 5))!;
        var push = new Move(new Square(0, 5), new Square(0, 6), MoveMode.MoveOnly);

        var expanded = _rule.Expand(state, pawn, push).ToList();

        Assert.Equal([push], expanded);
    }

    [Fact]
    public void Promote_PreservesPieceIdAndMarksHasMoved()
    {
        var pawn = new StandardPieceFactory().Create(PieceType.Pawn, id: 42, Side.White);

        var promoted = _rule.Promote(pawn, PieceType.Knight);

        Assert.Equal(42, promoted.Id);
        Assert.Equal(Side.White, promoted.Owner);
        Assert.Equal(PieceType.Knight, promoted.Type);
        Assert.True(promoted.HasMoved);
    }
}
