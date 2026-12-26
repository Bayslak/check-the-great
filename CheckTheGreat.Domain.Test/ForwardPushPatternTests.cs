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
}
