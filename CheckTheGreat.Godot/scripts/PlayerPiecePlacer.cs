using System;
using System.Collections.Generic;
using CheckTheGreat.Domain.Pieces;
using Godot;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class PlayerPiecePlacer : Node2D
{
    [Export] private GameManager _gameManager;
    [Export] private BoardManager _boardManager;
    [Export] private PieceManager _pieceManager;
    
    [Export] public bool Enabled;
    [Export] public int NumberOfPiecesToPlace;
    private int _numberOfPiecesPlaced;
    
    private HashSet<CellPosition> _startingTiles;

    public override void _Input(InputEvent @event)
    {
        if(!Enabled) return;
        
        base._Input(@event);

        if (@event is not InputEventMouseButton mouseEvent)
            return;

        if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed && !mouseEvent.IsEcho()) // study IsEcho()
        {
            if (NumberOfPiecesToPlace == _numberOfPiecesPlaced)
                Disable();
        }
    }

    public void Enable(int numberOfPiecesToPlace, HashSet<CellPosition> startingTiles)
    {
        Enabled = true;
        _startingTiles = startingTiles;
        
        NumberOfPiecesToPlace = numberOfPiecesToPlace;
        _numberOfPiecesPlaced = 0;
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
    }
}