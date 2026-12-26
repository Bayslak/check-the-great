using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record PieceDto(int Id, Side Owner, PieceType Type, bool HasMoved);
