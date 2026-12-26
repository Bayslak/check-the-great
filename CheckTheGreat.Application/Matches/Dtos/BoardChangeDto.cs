using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record BoardChangeDto(
    BoardChangeKind Kind,
    int PieceId,
    SquareDto From,
    SquareDto To,
    PieceType? NewType = null);
