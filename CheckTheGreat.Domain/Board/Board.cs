using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Board;

public sealed class Board
{
    private readonly HashSet<Square> _cells;
    private readonly Dictionary<Side, HashSet<Square>> _promotionSquares;

    public int Width { get; }
    public int Height { get; }
    public IEnumerable<Square> Squares => _cells;

    /// <param name="promotionSquares">
    /// Overrides the default promotion squares: for each column, the last square in the side's forward direction.
    /// </param>
    public Board(
        int width,
        int height,
        IEnumerable<Square>? holes = null,
        IReadOnlyDictionary<Side, IEnumerable<Square>>? promotionSquares = null)
    {
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException();
        Width = width;
        Height = height;
        _cells = [];

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            _cells.Add(new Square(x, y));

        foreach (var hole in holes ?? [])
            _cells.Remove(hole);

        _promotionSquares = new Dictionary<Side, HashSet<Square>>
        {
            [Side.White] = promotionSquares?.GetValueOrDefault(Side.White)?.ToHashSet() ?? DefaultPromotionSquares(Side.White),
            [Side.Black] = promotionSquares?.GetValueOrDefault(Side.Black)?.ToHashSet() ?? DefaultPromotionSquares(Side.Black)
        };
    }

    public bool Contains(Square square) => _cells.Contains(square);

    public bool IsPromotionSquare(Square square, Side side) => _promotionSquares[side].Contains(square);

    private HashSet<Square> DefaultPromotionSquares(Side side) => _cells
        .GroupBy(c => c.X)
        .Select(column => side == Side.White
            ? column.MaxBy(c => c.Y)
            : column.MinBy(c => c.Y))
        .ToHashSet();
}
