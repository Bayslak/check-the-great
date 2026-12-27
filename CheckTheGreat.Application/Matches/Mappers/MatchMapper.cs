using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Application.Matches.Mappers;

public sealed class MatchMapper : IMatchMapper
{
    public SquareDto ToDto(Square square) => new(square.X, square.Y);

    public Square ToDomain(SquareDto square) => new(square.X, square.Y);

    public BoardDto ToDto(Board board) =>
        new(board.Width, board.Height, board.Squares.Select(ToDto).ToArray());

    public PieceDto ToDto(Piece piece) =>
        new(piece.Id, piece.Owner, piece.Type, piece.HasMoved);

    public MoveDto ToDto(Move move) =>
        new(ToDto(move.From), ToDto(move.To), move.Kind, move.Promotion);

    public BoardChangeDto ToDto(BoardChange change) =>
        new(change.Kind, change.PieceId, ToDto(change.From), ToDto(change.To), change.NewType);

    public GameStateDto ToDto(GameState state) => new(
        ToDto(state.Board),
        state.Pieces.ToDictionary(p => ToDto(p.Key), p => ToDto(p.Value)),
        state.SideToMove,
        state.MovesCount,
        state.LastMove is { } last ? ToDto(last) : null);

    public MatchOutcomeDto ToDto(MatchOutcome outcome) =>
        new(outcome.IsOver, outcome.Winner, outcome.Reason, outcome.IsDraw);

    public MatchStatusDto ToStatusDto(MatchOutcome outcome, Side sideToMove, ControllerType controller) =>
        new(ToDto(outcome), sideToMove, controller);

    public TurnResultDto ToTurnResultDto(MoveResult result, bool isCheck, MatchStatusDto status) => new(
        ToDto(result.StateAfter),
        ToDto(result.Move),
        result.Move.Kind,
        result.Changes.Select(ToDto).ToArray(),
        isCheck,
        status);
}
