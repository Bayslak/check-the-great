using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches.Dtos;

/// <summary>
/// Result of a completed turn. Use <see cref="Kind"/> for effects/SFX and replay <see cref="Changes"/> in order for animations.
/// </summary>
public sealed record TurnResultDto(
    GameStateDto StateAfter,
    MoveDto Move,
    MoveKind Kind,
    IReadOnlyList<BoardChangeDto> Changes,
    bool IsCheck,
    MatchStatusDto Status);
