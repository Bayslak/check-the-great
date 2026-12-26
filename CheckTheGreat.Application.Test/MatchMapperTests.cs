using CheckTheGreat.Application.Matches;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Application.Matches.Mappers;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Testing;

namespace CheckTheGreat.Application.Test;

public class MatchMapperTests
{
    private readonly MatchMapper _mapper = new();

    [Fact]
    public void ToDto_GameState_MapsBoardPiecesAndLastMove()
    {
        var lastMove = new Move(new Square(4, 1), new Square(4, 3), MoveMode.MoveOnly, MoveKind.DoubleStep);
        var state = new GameStateBuilder()
            .WithBoard(6, 6, holes: [new Square(2, 2)])
            .WithPiece(4, 3, PieceType.Pawn, Side.White, hasMoved: true, id: 7)
            .WithSideToMove(Side.Black)
            .WithMovesCount(1)
            .WithLastMove(lastMove)
            .Build();

        var dto = _mapper.ToDto(state);

        Assert.Equal(6, dto.Board.Width);
        Assert.Equal(6, dto.Board.Height);
        Assert.Equal(35, dto.Board.Squares.Count);
        Assert.Equal(Side.Black, dto.SideToMove);
        Assert.Equal(1, dto.MovesCount);

        var piece = dto.Pieces[new SquareDto(4, 3)];
        Assert.Equal(7, piece.Id);
        Assert.Equal(PieceType.Pawn, piece.Type);
        Assert.True(piece.HasMoved);

        Assert.NotNull(dto.LastMove);
        Assert.Equal(new SquareDto(4, 1), dto.LastMove.From);
        Assert.Equal(new SquareDto(4, 3), dto.LastMove.To);
        Assert.Equal(MoveKind.DoubleStep, dto.LastMove.Kind);
    }

    [Fact]
    public void ToTurnResultDto_MapsChangesCheckAndStatus()
    {
        var move = new Move(new Square(0, 6), new Square(0, 7), MoveMode.MoveOnly, MoveKind.Promotion, PieceType.Queen);
        var stateAfter = new GameStateBuilder()
            .WithPiece(0, 7, PieceType.Queen, Side.White, hasMoved: true, id: 3)
            .WithSideToMove(Side.Black)
            .WithMovesCount(1)
            .WithLastMove(move)
            .Build();

        var movingPiece = new StandardPieceFactory().Create(PieceType.Pawn, id: 3, Side.White);
        var changes = new[]
        {
            new BoardChange(BoardChangeKind.Moved, 3, new Square(0, 6), new Square(0, 7)),
            new BoardChange(BoardChangeKind.Promoted, 3, new Square(0, 7), new Square(0, 7), PieceType.Queen)
        };
        var result = new MoveResult(stateAfter, move, movingPiece, null, changes);
        var status = _mapper.ToStatusDto(MatchOutcome.Ongoing, Side.Black, ControllerType.Cpu);

        var dto = _mapper.ToTurnResultDto(result, isCheck: true, status);

        Assert.True(dto.IsCheck);
        Assert.Equal(MoveKind.Promotion, dto.Kind);
        Assert.Equal(2, dto.Changes.Count);
        Assert.Equal(BoardChangeKind.Promoted, dto.Changes[1].Kind);
        Assert.Equal(PieceType.Queen, dto.Changes[1].NewType);
        Assert.Equal(ControllerType.Cpu, dto.Status.Controller);
    }
}
