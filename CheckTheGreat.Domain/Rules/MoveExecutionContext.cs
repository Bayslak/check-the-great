using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Rules;

/// <summary>
/// Mutable working copy used while a single move is being executed. Records every visible change in order.
/// </summary>
public sealed class MoveExecutionContext
{
    private readonly Dictionary<Square, Piece> _pieces;
    private readonly List<BoardChange> _changes = [];

    public MoveExecutionContext(GameState before)
    {
        Before = before;
        _pieces = before.Pieces.ToDictionary(p => p.Key, p => p.Value);
    }

    public GameState Before { get; }
    public Piece? FirstCaptured { get; private set; }
    public IReadOnlyDictionary<Square, Piece> Pieces => _pieces;
    internal Dictionary<Square, Piece> PieceMap => _pieces;
    public IReadOnlyList<BoardChange> Changes => _changes;

    public Piece? PieceAt(Square square) => _pieces.GetValueOrDefault(square);

    public void Relocate(Square from, Square to)
    {
        var piece = _pieces[from];

        if (_pieces.ContainsKey(to))
            throw new InvalidOperationException($"Square {to} is occupied.");

        _pieces.Remove(from);
        _pieces[to] = piece with { HasMoved = true };
        _changes.Add(new BoardChange(BoardChangeKind.Moved, piece.Id, from, to));
    }

    public void Capture(Square square)
    {
        if (!_pieces.Remove(square, out var captured))
            throw new InvalidOperationException($"No piece to capture at {square}.");

        FirstCaptured ??= captured;
        _changes.Add(new BoardChange(BoardChangeKind.Captured, captured.Id, square, square));
    }

    public void Replace(Square square, Piece piece)
    {
        _pieces[square] = piece;
        _changes.Add(new BoardChange(BoardChangeKind.Promoted, piece.Id, square, square, piece.Type));
    }
}
