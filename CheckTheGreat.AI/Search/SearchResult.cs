using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.AI.Search;

/// <param name="Score">Relative to the side to move in the searched state: positive means that side is better.</param>
public sealed record SearchResult(Move? Move, float Score, int CompletedDepth, long VisitedNodes);
