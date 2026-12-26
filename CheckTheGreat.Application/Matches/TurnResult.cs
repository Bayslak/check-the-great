using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches;

/// <summary>
/// Result of a completed turn. Use <see cref="Kind"/> for effects/SFX and replay <see cref="Changes"/> in order for animations.
/// </summary>
public sealed record TurnResult(
    GameState StateAfter,
    Move Move,
    MoveKind Kind,
    IReadOnlyList<BoardChange> Changes,
    bool IsCheck,
    MatchStatus Status);
