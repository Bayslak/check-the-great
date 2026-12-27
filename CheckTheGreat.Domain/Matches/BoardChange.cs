using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Matches;

public enum BoardChangeKind
{
    Moved,
    Captured,
    Promoted
}

/// <summary>
/// A single visible change caused by a move. For Captured and Promoted, From equals To.
/// </summary>
public sealed record BoardChange(
    BoardChangeKind Kind,
    int PieceId,
    Square From,
    Square To,
    PieceType? NewType = null);
