using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record MatchStatusDto(
    MatchOutcomeDto Outcome,
    Side SideToMove,
    ControllerType Controller);
