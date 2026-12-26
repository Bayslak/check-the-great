using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces.Movement;

namespace CheckTheGreat.Domain.Pieces;

public sealed class StandardPieceFactory : IPieceFactory
{
    public static readonly (int X, int Y)[] Orthogonal = [(0, 1), (1, 0), (0, -1), (-1, 0)];
    public static readonly (int X, int Y)[] Diagonal = [(1, 1), (1, -1), (-1, 1), (-1, -1)];
    public static readonly (int X, int Y)[] AllDirections = [.. Orthogonal, .. Diagonal];
    public static readonly (int X, int Y)[] KnightJumps =
        [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)];

    public Piece Create(PieceType type, int id, Side owner) => type switch
    {
        PieceType.Pawn => new Piece(id, owner, type,
            [new ForwardPushPattern(), new ForwardDiagonalCapturePattern()],
            PieceAbility.DoubleStep | PieceAbility.CanPromote |
            PieceAbility.EnPassantCapturer | PieceAbility.EnPassantTarget),
        PieceType.Knight => new Piece(id, owner, type, [new LeapPattern(KnightJumps)]),
        PieceType.Bishop => new Piece(id, owner, type, [new SlidePattern(Diagonal)]),
        PieceType.Rook => new Piece(id, owner, type, [new SlidePattern(Orthogonal)], PieceAbility.CastlingPartner),
        PieceType.Queen => new Piece(id, owner, type, [new SlidePattern(AllDirections)]),
        PieceType.King => new Piece(id, owner, type, [new SlidePattern(AllDirections, maxRange: 1)],
            PieceAbility.Royal | PieceAbility.CanCastle),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
