namespace CheckTheGreat.Domain.Pieces;

[Flags]
public enum PieceAbility
{
    None = 0,
    Royal = 1 << 0,
    CanCastle = 1 << 1,
    CastlingPartner = 1 << 2,
    DoubleStep = 1 << 3,
    CanPromote = 1 << 4,
    EnPassantCapturer = 1 << 5,
    EnPassantTarget = 1 << 6
}
