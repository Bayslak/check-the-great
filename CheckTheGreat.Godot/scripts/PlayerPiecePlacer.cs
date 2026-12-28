using System;
using System.Collections.Generic;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Pieces;
using Godot;
using Microsoft.VisualBasic;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class PlayerPiecePlacer : Node2D
{
    [Export] private GameManager _gameManager;
    [Export] private BoardManager _boardManager;
    [Export] private PieceManager _pieceManager;
    
    [Export] private PlayerPiecePlacerUi _ui;
    
    [Export] public bool Enabled;
    [Export] public int NumberOfPiecesToPlace;
    private int _numberOfPiecesPlaced;
    
    private HashSet<CellPosition> _startingTiles;
    private int _startingId = 999;
    private PieceType _selectedPieceType;

    public override void _Input(InputEvent @event)
    {
        if(!Enabled) return;
        
        base._Input(@event);

        if (@event is not InputEventMouseButton mouseEvent)
            return;

        if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed && !mouseEvent.IsEcho()) // study IsEcho()
        {
            PlacePiece();
            //@event.Dispose();
            
            if (NumberOfPiecesToPlace == _numberOfPiecesPlaced)
                Disable();
        }
    }

    public void Enable(HashSet<CellPosition> startingTiles, PieceInitialization[] friendlies, int? numberOfPiecesToPlace = null)
    {
        Enabled = true;
        _startingTiles = startingTiles;
        
        NumberOfPiecesToPlace = numberOfPiecesToPlace ?? friendlies.Length;
        _numberOfPiecesPlaced = 0;
        _startingId = 999;

        _ui.Enable(this, friendlies);
    }

    public override void _Process(double d)
    {
        if (Enabled && _numberOfPiecesPlaced == NumberOfPiecesToPlace)
            Disable();
    }
    
    public void Disable()
    {
        Enabled = false;
        
        // I dont like calling GameManager methods
        _gameManager.PlayerPiecePlacerDisabled();
        _startingTiles = null;

        _ui.Disable();
    }

    public void ChangeSelectedPieceType(PieceType selectedPieceType)
    {
        _selectedPieceType = selectedPieceType;
    }
    
    private void PlacePiece()
    {
        
        if (_boardManager.HoveredCell == null)
        {
            //GD.PrintErr("Wtf you doing bro?");
            return;
        }
        
        var position = _boardManager.GetCellPositionByCell(_boardManager.HoveredCell);

        if (!_startingTiles.Contains(position))
        {
            GD.PrintErr("You can't here bro.");
            return;
        }
        
        _selectedPieceType = _ui.SelectedPieceType;
        _pieceManager.SpawnPawn(_startingId, position, _selectedPieceType, Side.White);

        var factory = new StandardPieceFactory(); // think of something different here, i dont like initializing a factory every time i place a piece
        _gameManager.Match.AddPlayerPiece(new Square(position.Col - 1, position.Row - 1), factory.Create(_selectedPieceType, _startingId, Side.White));

        _numberOfPiecesPlaced++;
        _startingId++;
        
        _ui.UpdatePieceAvaiableUi(_selectedPieceType);
    }
}