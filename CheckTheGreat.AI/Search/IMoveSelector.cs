using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.AI.Search;

public interface IMoveSelector
{
    SearchResult ChooseMove(GameState state, SearchOptions? options = null, CancellationToken cancellationToken = default);
}
