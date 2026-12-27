namespace CheckTheGreat.Domain.Matches;

public sealed class Match
{
    private readonly List<GameState> _gameStates;

    public Match(GameState initialState)
    {
        ArgumentNullException.ThrowIfNull(initialState);
        _gameStates = [initialState];
    }

    /// <summary>
    /// Ordered from the initial state to the current one.
    /// </summary>
    public IReadOnlyList<GameState> GameStates => _gameStates;

    public GameState CurrentGameState => _gameStates[^1];

    public void AddGameState(GameState gameState)
    {
        ArgumentNullException.ThrowIfNull(gameState);

        if (gameState.LastMove is null)
            throw new ArgumentException("A new state must be produced by a move.", nameof(gameState));

        if (gameState.SideToMove == CurrentGameState.SideToMove)
            throw new ArgumentException("The turn must pass to the opponent.", nameof(gameState));

        _gameStates.Add(gameState);
    }
}
