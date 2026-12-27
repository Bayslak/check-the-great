using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Matches;

public sealed class GameState
{
    private readonly Dictionary<Square, Piece> _pieces;

    public Board.Board Board { get; }
    public Side SideToMove { get; }
    public int MovesCount { get; }

    /// <summary>
    /// The move that produced this state; null for the initial state.
    /// </summary>
    public Move? LastMove { get; }

    public IEnumerable<KeyValuePair<Square, Piece>> Pieces => _pieces;
    internal IReadOnlyDictionary<Square, Piece> PieceMap => _pieces;

    public GameState(
        Board.Board board,
        IEnumerable<KeyValuePair<Square, Piece>> pieces,
        Side sideToMove,
        int movesCount = 0,
        Move? lastMove = null)
    {
        ArgumentNullException.ThrowIfNull(board);
        ArgumentNullException.ThrowIfNull(pieces);
        ArgumentOutOfRangeException.ThrowIfNegative(movesCount);

        Board = board;
        SideToMove = sideToMove;
        MovesCount = movesCount;
        LastMove = lastMove;

        _pieces = pieces.ToDictionary(p => p.Key, p => p.Value);

        if (_pieces.Any(p => !board.Contains(p.Key)))
            throw new ArgumentException("Piece not on the board.");

        if (_pieces.Values.Select(p => p.Id).Distinct().Count() != _pieces.Count)
            throw new ArgumentException("IDs must be unique.");
    }

    internal GameState(
        Board.Board board,
        Dictionary<Square, Piece> pieces,
        Side sideToMove,
        int movesCount,
        Move? lastMove)
    {
        Board = board;
        _pieces = pieces;
        SideToMove = sideToMove;
        MovesCount = movesCount;
        LastMove = lastMove;
    }

    public Piece? PieceAt(Square square) => _pieces.GetValueOrDefault(square);

    public bool IsEmpty(Square square) => Board.Contains(square) && !_pieces.ContainsKey(square);

    public IEnumerable<KeyValuePair<Square, Piece>> PiecesOf(Side side) => _pieces.Where(p => p.Value.Owner == side);

    public GameState WithPiece(Square square, Piece piece)
    {
        var copy = new Dictionary<Square, Piece>(_pieces) { [square] = piece };
        return new GameState(Board, copy, SideToMove, MovesCount, LastMove);
    }

    public void AddPiece(Square square, Piece piece)
    {
        ArgumentNullException.ThrowIfNull(piece);

        if (!_pieces.TryAdd(square, piece))
            throw new ArgumentException("The square already has a piece on it.");
    }
}
