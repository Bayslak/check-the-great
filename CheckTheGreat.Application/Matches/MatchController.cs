using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Application.Matches.Mappers;
using CheckTheGreat.Domain;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;

namespace CheckTheGreat.Application.Matches;

#pragma warning disable CS0618
[Obsolete(LegacyApi.Message)]
public sealed class MatchController
{
    private readonly Match _match;
    private readonly IGameRulesFacade _rules;
    private readonly MatchSettings _settings;
    private readonly MatchMapper _mapper = new();
    private readonly MatchFacade _facade;

    public MatchController(
        GameState initialState,
        IGameRulesFacade rules,
        MatchSettings settings,
        IMoveSelector whiteAi,
        IMoveSelector blackAi)
    {
        _match = new Match(initialState);
        _rules = rules;
        _settings = settings;
        _facade = new MatchFacade(_match, rules, settings, whiteAi, blackAi, _mapper);
    }

    public bool IsThinking => _facade.IsThinking;

    public GameState GetState() => _match.CurrentGameState;

    public GameOutcome GetOutcome()
    {
        var outcome = _facade.GetStatus().Outcome;

        if (!outcome.IsOver)
            return GameOutcome.Ongoing;

        if (outcome.Winner is not { } winner)
            return GameOutcome.Draw;

        return _settings.ControllerFor(winner) == ControllerType.Human
            ? GameOutcome.HumanWin
            : GameOutcome.ComputerWin;
    }

    public IReadOnlyList<Move> GetCandidateMoves(GameState gameState, Square fromSqr, int pieceId)
    {
        var piece = _match.CurrentGameState.PieceAt(fromSqr);

        if (piece?.Id != pieceId)
            return [];

        return _rules.GetLegalMovesFrom(_match.CurrentGameState, fromSqr)
            .GroupBy(m => m.To)
            .Select(group => group.FirstOrDefault(m => m.Promotion == PieceType.Queen) is { } queen && queen != default
                ? queen
                : group.First())
            .ToArray();
    }

    public MoveResult PlayHumanMove(Side side, Move move)
    {
        var before = _match.CurrentGameState;

        if (side != before.SideToMove)
            throw new InvalidOperationException("Wrong side turn.");

        var turn = _facade.PlayHumanMove(_mapper.ToDto(move));
        return ToMoveResult(before, turn);
    }

    public async Task<MoveResult> PlayCpuMoveAsync(
        SearchOptions options,
        CancellationToken cancellationToken = default)
    {
        var before = _match.CurrentGameState;
        var turn = await _facade.PlayCpuMoveAsync(options, cancellationToken);
        return ToMoveResult(before, turn);
    }

    private MoveResult ToMoveResult(GameState before, TurnResultDto turn)
    {
        var after = _match.CurrentGameState;
        var move = after.LastMove!.Value;

        var movingPiece = before.PieceAt(move.From)
                          ?? throw new InvalidOperationException("No piece at the starting square.");

        var capturedChange = turn.Changes.FirstOrDefault(c => c.Kind == BoardChangeKind.Captured);
        var capturedPiece = capturedChange is not null ? before.PieceAt(_mapper.ToDomain(capturedChange.From)) : null;

        var changes = turn.Changes
            .Select(c => new BoardChange(c.Kind, c.PieceId, _mapper.ToDomain(c.From), _mapper.ToDomain(c.To), c.NewType))
            .ToArray();

        return new MoveResult(after, move, movingPiece, capturedPiece, changes);
    }
}
#pragma warning restore CS0618
