using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record GameStateDto(
    BoardDto Board,
    IReadOnlyDictionary<SquareDto, PieceDto> Pieces,
    Side SideToMove,
    int MovesCount,
    MoveDto? LastMove);
