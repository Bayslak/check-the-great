using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record MoveDto(
    SquareDto From,
    SquareDto To,
    MoveKind Kind = MoveKind.Normal,
    PieceType? Promotion = null);
