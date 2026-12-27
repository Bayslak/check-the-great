using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches.Dtos;

public sealed record MatchOutcomeDto(bool IsOver, Side? Winner, OutcomeReason Reason, bool IsDraw);
