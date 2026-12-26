using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Application.Matches.Mappers;

public interface IMatchMapper
{
    SquareDto ToDto(Square square);
    Square ToDomain(SquareDto square);
    MoveDto ToDto(Move move);
    BoardChangeDto ToDto(BoardChange change);
    GameStateDto ToDto(GameState state);
    MatchOutcomeDto ToDto(MatchOutcome outcome);
    MatchStatusDto ToStatusDto(MatchOutcome outcome, Side sideToMove, ControllerType controller);
    TurnResultDto ToTurnResultDto(MoveResult result, bool isCheck, MatchStatusDto status);
}
