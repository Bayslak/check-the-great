using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using DomainBoard = CheckTheGreat.Domain.Board.Board;

namespace CheckTheGreat.Domain.Test;

public class BoardTests
{
    [Fact]
    public void Contains_RespectsDimensionsAndHoles()
    {
        var hole = new Square(2, 2);
        var board = new DomainBoard(5, 5, holes: [hole]);

        Assert.True(board.Contains(new Square(0, 0)));
        Assert.True(board.Contains(new Square(4, 4)));
        Assert.False(board.Contains(hole));
        Assert.False(board.Contains(new Square(-1, 0)));
        Assert.False(board.Contains(new Square(5, 0)));
    }

    [Fact]
    public void IsPromotionSquare_DefaultsToFarthestSquarePerColumnAccountingForHoles()
    {
        var board = new DomainBoard(4, 4, holes: [new Square(1, 3), new Square(2, 0)]);

        Assert.True(board.IsPromotionSquare(new Square(0, 3), Side.White));
        Assert.True(board.IsPromotionSquare(new Square(1, 2), Side.White));
        Assert.False(board.IsPromotionSquare(new Square(1, 3), Side.White));

        Assert.True(board.IsPromotionSquare(new Square(0, 0), Side.Black));
        Assert.True(board.IsPromotionSquare(new Square(2, 1), Side.Black));
        Assert.False(board.IsPromotionSquare(new Square(2, 0), Side.Black));
    }

    [Fact]
    public void IsPromotionSquare_UsesCustomPromotionSquaresWhenProvided()
    {
        var custom = new Dictionary<Side, IEnumerable<Square>>
        {
            [Side.White] = [new Square(2, 2)],
            [Side.Black] = [new Square(1, 1)]
        };
        var board = new DomainBoard(4, 4, promotionSquares: custom);

        Assert.True(board.IsPromotionSquare(new Square(2, 2), Side.White));
        Assert.False(board.IsPromotionSquare(new Square(2, 3), Side.White));
        Assert.True(board.IsPromotionSquare(new Square(1, 1), Side.Black));
        Assert.False(board.IsPromotionSquare(new Square(1, 0), Side.Black));
    }
}
