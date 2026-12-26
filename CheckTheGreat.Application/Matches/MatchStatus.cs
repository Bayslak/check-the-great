using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches;

public sealed record MatchStatus(
    MatchOutcome Outcome,
    Side SideToMove,
    ControllerType Controller);
