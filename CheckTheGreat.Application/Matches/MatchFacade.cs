using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Application.Matches.Mappers;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;

namespace CheckTheGreat.Application.Matches;

public sealed class MatchFacade(
    Match match,
    IGameRulesFacade rules,
    MatchSettings settings,
    IMoveSelector whiteAi,
    IMoveSelector blackAi,
    IMatchMapper? mapper = null)
{
    private readonly IMatchMapper _mapper = mapper ?? new MatchMapper();

    public MatchFacade(
        GameState initialState,
        IGameRulesFacade rules,
        MatchSettings settings,
        IMoveSelector whiteAi,
        IMoveSelector blackAi,
        IMatchMapper? mapper = null)
        : this(new Match(initialState), rules, settings, whiteAi, blackAi, mapper)
    {
    }

    public bool IsThinking { get; private set; }

    public GameStateDto GetState() => _mapper.ToDto(match.CurrentGameState);

    public IReadOnlyList<GameStateDto> GetHistory() =>
        match.GameStates.Select(_mapper.ToDto).ToArray();

    public MatchStatusDto GetStatus() => BuildStatus(match.CurrentGameState);

    public IReadOnlyList<MoveDto> GetLegalMovesFrom(SquareDto from) =>
        rules.GetLegalMovesFrom(match.CurrentGameState, _mapper.ToDomain(from))
            .Select(_mapper.ToDto)
            .ToArray();

    public TurnResultDto PlayHumanMove(MoveDto move)
    {
        var state = EnsureTurn(ControllerType.Human);
        var legalMove = ResolveLegalMove(state, move);
        return ApplyAndEvaluate(state, legalMove);
    }

    public async Task<TurnResultDto> PlayCpuMoveAsync(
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

    public void AddPlayerPiece(Square square, Piece piece)
    {
        match.CurrentGameState.AddPiece(square, piece);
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

    private Move ResolveLegalMove(GameState state, MoveDto move)
    {
        var from = _mapper.ToDomain(move.From);
        var to = _mapper.ToDomain(move.To);

        var matched = rules.GetLegalMovesFrom(state, from)
            .Cast<Move?>()
            .FirstOrDefault(m => m!.Value.To == to && m.Value.Promotion == move.Promotion);

        return matched ?? throw new ArgumentException("Move is not legal.", nameof(move));
    }

    private void ValidateMove(GameState state, Move move)
    {
        if (!rules.IsLegal(state, move))
            throw new ArgumentException("Move is not legal.", nameof(move));
    }

    private TurnResultDto ApplyAndEvaluate(GameState state, Move move)
    {
        var result = rules.Execute(state, move);
        match.AddGameState(result.StateAfter);

        var status = BuildStatus(result.StateAfter);
        var isCheck = rules.IsInCheck(result.StateAfter, result.StateAfter.SideToMove);

        return _mapper.ToTurnResultDto(result, isCheck, status);
    }

    private MatchStatusDto BuildStatus(GameState state) =>
        _mapper.ToStatusDto(rules.GetOutcome(state), state.SideToMove, settings.ControllerFor(state.SideToMove));
    
}
