using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Testing;

public sealed class GameStateBuilder
{
    private readonly IPieceFactory _factory;
    private readonly Dictionary<Square, Piece> _pieces = [];
    private int _width = 8;
    private int _height = 8;
    private IEnumerable<Square>? _holes;
    private IReadOnlyDictionary<Side, IEnumerable<Square>>? _promotionSquares;
    private Side _sideToMove = Side.White;
    private int _movesCount;
    private Move? _lastMove;
    private int _nextId = 1;

    public GameStateBuilder(IPieceFactory? factory = null)
    {
        _factory = factory ?? new StandardPieceFactory();
    }

    public GameStateBuilder WithBoard(
        int width,
        int height,
        IEnumerable<Square>? holes = null,
        IReadOnlyDictionary<Side, IEnumerable<Square>>? promotionSquares = null)
    {
        _width = width;
        _height = height;
        _holes = holes;
        _promotionSquares = promotionSquares;
        return this;
    }

    public GameStateBuilder WithPiece(int x, int y, PieceType type, Side owner, bool hasMoved = false, int? id = null)
    {
        var pieceId = id ?? _nextId++;
        var piece = _factory.Create(type, pieceId, owner) with { HasMoved = hasMoved };
        _pieces[new Square(x, y)] = piece;
        return this;
    }

    public GameStateBuilder WithPiece(Square square, Piece piece)
    {
        _pieces[square] = piece;
        return this;
    }

    public GameStateBuilder WithSideToMove(Side side)
    {
        _sideToMove = side;
        return this;
    }

    public GameStateBuilder WithMovesCount(int movesCount)
    {
        _movesCount = movesCount;
        return this;
    }

    public GameStateBuilder WithLastMove(Move move)
    {
        _lastMove = move;
        return this;
    }

    public GameState Build() =>
        new(new Board(_width, _height, _holes, _promotionSquares), _pieces, _sideToMove, _movesCount, _lastMove);
}
