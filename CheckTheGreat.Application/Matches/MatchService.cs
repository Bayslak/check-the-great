using CheckTheGreat.AI.Search;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules;

namespace CheckTheGreat.Application.Matches;

public sealed class MatchService(
    Match match,
    IGameRules rules,
    MatchSettings settings,
    IMoveSelector whiteAi,
    IMoveSelector blackAi)
{
    public MatchService(
        GameState initialState,
        IGameRules rules,
        MatchSettings settings,
        IMoveSelector whiteAi,
        IMoveSelector blackAi)
        : this(new Match(initialState), rules, settings, whiteAi, blackAi)
    {
    }

    public bool IsThinking { get; private set; }

    public GameState GetState() => match.CurrentGameState;

    public IReadOnlyList<GameState> GetHistory() => match.GameStates;

    public MatchStatus GetStatus() => BuildStatus(match.CurrentGameState);

    public IReadOnlyList<Move> GetLegalMovesFrom(Square from) =>
        rules.GetLegalMovesFrom(match.CurrentGameState, from);

    public TurnResult PlayHumanMove(Move move)
    {
        var state = EnsureTurn(ControllerType.Human);
        ValidateMove(state, move);
        return ApplyAndEvaluate(state, move);
    }

    public async Task<TurnResult> PlayCpuMoveAsync(
        SearchOptions options,
        CancellationToken cancellationToken = default)
    {
        var snapshot = EnsureTurn(ControllerType.Cpu);

        if (IsThinking)
            throw new InvalidOperationException("A search is already in progress.");

        var ai = snapshot.SideToMove == Side.White ? whiteAi : blackAi;

        IsThinking = true;

        try
        {
            var move = await SelectCpuMoveAsync(snapshot, ai, options, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            EnsureStateUnchanged(snapshot);
            ValidateMove(snapshot, move);

            return ApplyAndEvaluate(snapshot, move);
        }
        finally
        {
            IsThinking = false;
        }
    }

    private GameState EnsureTurn(ControllerType expectedController)
    {
        var state = match.CurrentGameState;
        var outcome = rules.GetOutcome(state);

        if (outcome.IsOver)
            throw new InvalidOperationException("Game is not ongoing.");

        if (settings.ControllerFor(state.SideToMove) != expectedController)
            throw new InvalidOperationException($"This side is not controlled by {expectedController}.");

        return state;
    }

    private static async Task<Move> SelectCpuMoveAsync(
        GameState snapshot,
        IMoveSelector ai,
        SearchOptions options,
        CancellationToken cancellationToken)
    {
        var decision = await Task.Run(
            () => ai.ChooseMove(snapshot, options, cancellationToken),
            cancellationToken);

        return decision.Move ?? throw new InvalidOperationException("AI did not return a move.");
    }

    private void EnsureStateUnchanged(GameState snapshot)
    {
        if (!ReferenceEquals(match.CurrentGameState, snapshot))
            throw new InvalidOperationException("Game changed during search.");
    }

    private void ValidateMove(GameState state, Move move)
    {
        if (!rules.IsLegal(state, move))
            throw new ArgumentException("Move is not legal.", nameof(move));
    }

    private TurnResult ApplyAndEvaluate(GameState state, Move move)
    {
        var result = rules.Execute(state, move);
        match.AddGameState(result.StateAfter);

        var status = BuildStatus(result.StateAfter);
        var isCheck = rules.IsInCheck(result.StateAfter, result.StateAfter.SideToMove);

        return new TurnResult(
            result.StateAfter,
            result.Move,
            result.Move.Kind,
            result.Changes,
            isCheck,
            status);
    }

    private MatchStatus BuildStatus(GameState state) =>
        new(rules.GetOutcome(state), state.SideToMove, settings.ControllerFor(state.SideToMove));
}
