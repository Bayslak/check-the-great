namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record BoardDto(int Width, int Height, IReadOnlyList<SquareDto> Squares);
