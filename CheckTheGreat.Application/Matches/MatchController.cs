using CheckTheGreat.AI.Search;
using CheckTheGreat.Domain;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;

namespace CheckTheGreat.Application.Matches;

#pragma warning disable CS0618
[Obsolete(LegacyApi.Message)]
public sealed class MatchController(
    GameState initialState,
    IGameRules rules,
    MatchSettings settings,
    IMoveSelector whiteAi,
    IMoveSelector blackAi)
{
    private readonly MatchService _service = new(initialState, rules, settings, whiteAi, blackAi);

    public bool IsThinking => _service.IsThinking;

    public GameState GetState() => _service.GetState();

    public GameOutcome GetOutcome()
    {
        var outcome = _service.GetStatus().Outcome;

        if (!outcome.IsOver)
            return GameOutcome.Ongoing;

        if (outcome.Winner is not { } winner)
            return GameOutcome.Draw;

        return settings.ControllerFor(winner) == ControllerType.Human
            ? GameOutcome.HumanWin
            : GameOutcome.ComputerWin;
    }

    public IReadOnlyList<Move> GetCandidateMoves(GameState gameState, Square fromSqr, int pieceId)
    {
        var piece = _service.GetState().PieceAt(fromSqr);

        if (piece?.Id != pieceId)
            return [];

        return _service.GetLegalMovesFrom(fromSqr)
            .GroupBy(m => m.To)
            .Select(group => group.FirstOrDefault(m => m.Promotion == PieceType.Queen) is { } queen && queen != default
                ? queen
                : group.First())
            .ToArray();
    }

    public MoveResult PlayHumanMove(Side side, Move move)
    {
        var before = _service.GetState();

        if (side != before.SideToMove)
            throw new InvalidOperationException("Wrong side turn.");

        var turn = _service.PlayHumanMove(move);
        return ToMoveResult(before, turn);
    }

    public async Task<MoveResult> PlayCpuMoveAsync(
        SearchOptions options,
        CancellationToken cancellationToken = default)
    {
        var before = _service.GetState();
        var turn = await _service.PlayCpuMoveAsync(options, cancellationToken);
        return ToMoveResult(before, turn);
    }

    private static MoveResult ToMoveResult(GameState before, TurnResult turn)
    {
        var movingPiece = before.PieceAt(turn.Move.From)
                          ?? throw new InvalidOperationException("No piece at the starting square.");

        var capturedChange = turn.Changes.FirstOrDefault(c => c.Kind == BoardChangeKind.Captured);
        var capturedPiece = capturedChange is not null ? before.PieceAt(capturedChange.From) : null;

        return new MoveResult(turn.StateAfter, turn.Move, movingPiece, capturedPiece, turn.Changes);
    }
}
#pragma warning restore CS0618
