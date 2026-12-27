#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using Godot;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class TurnManager : Node2D
{
    [Export] public bool Enabled { get; set; }
    [Export] public Turn Turn { get; set; } = Turn.None;

    private GameManager _gameManager = null!;
    private BoardManager _boardManager = null!;
    private PieceManager _pieceManager = null!;

    private Piece? _selectedPiece;
    private CellPosition _selectedPieceStartingPosition;
    private readonly Dictionary<CellPosition, List<MoveDto>> _possibleMoves = [];

    public override void _Input(InputEvent @event)
    {
        if(!Enabled || Turn != Turn.Human) return;
        
        base._Input(@event);
        
        if(@event is not InputEventMouseButton mouseEvent)
            return;

        if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed && !mouseEvent.IsEcho())
            HandlePlayerTurnClick();
    }

    private void HandlePlayerTurnClick()
    {
        if (_boardManager.HoveredCell == null)
        {
            GD.PrintErr("Wtf you doing bro?");
            return;
        }
        
        var position = _boardManager.GetCellPositionByCell(_boardManager.HoveredCell);
        _pieceManager.Pieces.TryGetValue(position, out var piece);
        
        if (piece?.House == Side.White)
        {
            _boardManager.UnsetPossibleMoves();
            _possibleMoves.Clear();
            
            _selectedPiece = piece;
            _selectedPieceStartingPosition = position;
            
            var candidateMoves = _gameManager.Match
                .GetLegalMovesFrom(new SquareDto(_selectedPieceStartingPosition.Col - 1, _selectedPieceStartingPosition.Row - 1));
            
            //GD.Print(candidateMoves);

            var possibleCellPositions = new HashSet<CellPosition>();
            foreach (var move in candidateMoves)
            {
                var cellPosition = new CellPosition(move.To.X + 1, move.To.Y + 1);
                var listOfMoves = _possibleMoves.GetValueOrDefault(cellPosition);

                if (listOfMoves != null)
                    listOfMoves.Add(move);
                else
                    _possibleMoves.Add(cellPosition, [move]);

                possibleCellPositions.Add(cellPosition);
            }
            
            _boardManager.HighlightPossibleMoves(possibleCellPositions);
        }
        else
        {
            if (_selectedPiece != null)
            {
                _possibleMoves.TryGetValue(position, out var move);

                if (move == null) // ti odio rotty?
                    return;

                var moveResult = _gameManager.Match.PlayHumanMove(move.First());
                _gameManager.UseMoveResult(moveResult);
                _boardManager.UnsetPossibleMoves();
            }
        }
    }

    public void Enable(GameManager gameManager, BoardManager boardManager, PieceManager pieceManager)
    {
        GD.Print("TurnManager Enabled");
        Enabled = true;
        
        Turn = Turn.Human;
        
        _gameManager = gameManager;
        _boardManager = boardManager;
        _pieceManager = pieceManager;
        
        _selectedPiece = null;
        _possibleMoves.Clear();
    }

    public void Disable()
    {
        GD.Print("TurnManager Disabled");
        Enabled = false;
    }

    public void AdvanceTurn()
    {
        _possibleMoves.Clear();
        _boardManager.UnsetPossibleMoves();
        
        switch (Turn)
        {
            case Turn.Human:
                Turn = Turn.Cpu;
                PlayCpuTurn();
                break;
            case Turn.Cpu:
                Turn = Turn.Human;
                break;
            default:
                GD.PrintErr($"Yo bro, this is weird.. Turn: {Turn.ToString()}");
                break;
        }
    }

    private async void PlayCpuTurn()
    {
        double randomSeconds = GD.RandRange(0.2f, 0.8f);
        await ToSignal(GetTree().CreateTimer(randomSeconds), SceneTreeTimer.SignalName.Timeout); // magic shit to learn
        
        var moveResult = await _gameManager.Match.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 3));
        _gameManager.UseMoveResult(moveResult);
    }
}

public enum Turn { None, Human, Cpu }