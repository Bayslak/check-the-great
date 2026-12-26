using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Domain.Matches;

// V2-MIGRATION: MoveMode is only read by the v1 Godot integration; MoveKind replaces it.
public enum MoveMode
{
    MoveOnly,
    CaptureOnly,
    MoveOrCapture
}

[Flags]
public enum MoveKind
{
    Normal = 0,
    Capture = 1 << 0,
    DoubleStep = 1 << 1,
    EnPassant = 1 << 2,
    Castling = 1 << 3,
    Promotion = 1 << 4
}

public readonly record struct Move(
    Square From,
    Square To,
    MoveMode Mode,
    MoveKind Kind = MoveKind.Normal,
    PieceType? Promotion = null)
{
    public bool Is(MoveKind kind) => (Kind & kind) == kind;
}
