using System.Collections.Generic;
using CheckTheGreat.Domain.Pieces;
using Godot;

public partial class PromotionPanel : Control
{
    [Export] public CanvasLayer CanvasLayer;
    [Export] private VBoxContainer _promotionsContainer;
    [Signal] public delegate void PieceChosenEventHandler(PieceType type);

    [Export] private Button _queenButton, _rookButton, _bishopButton, _knightButton;
    
    public override void _Ready()
    {
        _queenButton.Pressed += () => EmitSignalPieceChosen(PieceType.Queen);
        _rookButton.Pressed += () => EmitSignalPieceChosen(PieceType.Rook);
        _bishopButton.Pressed += () => EmitSignalPieceChosen(PieceType.Bishop);
        _knightButton.Pressed += () => EmitSignalPieceChosen(PieceType.Knight);
    }
}