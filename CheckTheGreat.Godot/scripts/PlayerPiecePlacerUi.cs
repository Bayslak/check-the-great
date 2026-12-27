using Godot;
using System;
using System.Linq;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Godot.scripts;
using Godot.Collections;

public partial class PlayerPiecePlacerUi : Node2D
{
    private PlayerPiecePlacer _playerPiecePlacer;

    [Export] private CanvasLayer _canvas;
    [Export] private VBoxContainer _vBoxLabelContainer;
    [Export] private PackedScene _playerPieceLabel;
    // Do we really need a dictionary?
    private readonly Dictionary<PieceType, PieceAvaiableTypeLabel> _playerAvaiablePiecesLabel = new Dictionary<PieceType, PieceAvaiableTypeLabel>();

    private PieceAvaiableTypeLabel _selectedPieceTypeLabel;

    [Export] private Button _startButton;

    public PieceType SelectedPieceType => _selectedPieceTypeLabel.PieceType;
    
    public void Enable(PlayerPiecePlacer piecePlacer, PieceInitialization[] friendlies)
    {
        _canvas.Show();
        
        _playerPiecePlacer = piecePlacer;
        _playerAvaiablePiecesLabel.Clear();

        var pieces = new Dictionary<PieceType, int>();
        
        foreach (var friendly in friendlies)
        {
            if (pieces.TryGetValue(friendly.PieceType, out var value))
            {
                pieces[friendly.PieceType] = value + 1;
            }
            else
            {
                pieces[friendly.PieceType] = 1;
            }
        }

        foreach (var piece in pieces)
        {
            _ = CreateLabelForType(piece.Key, piece.Value);
        }

        var firstLabel = _playerAvaiablePiecesLabel.First().Value;
        _selectedPieceTypeLabel = firstLabel;
        firstLabel.Select();

        _startButton.Pressed += HandlePressedBtnEvent;
    }

    public void UpdatePieceAvaiableUi(PieceType removedPiece)
    {
        if (!_playerAvaiablePiecesLabel.TryGetValue(removedPiece, out var patLabel))
            return;

        if (patLabel.Amount == 1)
        {
            _playerAvaiablePiecesLabel[removedPiece].Deselect();
            _playerAvaiablePiecesLabel[removedPiece].Clicked -= HandleClickedEvent;
            _playerAvaiablePiecesLabel[removedPiece].QueueFree();
            _playerAvaiablePiecesLabel.Remove(removedPiece);
        }
        else
        {
            _playerAvaiablePiecesLabel[removedPiece].Amount--;
        }

        foreach (var pieceAvaiableTypeLabel in _playerAvaiablePiecesLabel.Values)
        {
            pieceAvaiableTypeLabel.UpdateLabel();   
        }

        if (!_playerAvaiablePiecesLabel.Values.Any(s => s.IsSelected))
        {
            if (_playerAvaiablePiecesLabel.Count == 0)
                return;
            
            _selectedPieceTypeLabel = _playerAvaiablePiecesLabel.First().Value;
            _playerAvaiablePiecesLabel.First().Value.Select();
        }
    }
    
    public void Disable()
    {
        _startButton.Pressed -= HandlePressedBtnEvent;

        foreach (var label in _playerAvaiablePiecesLabel.Values)
        {
            label.Clicked -= HandleClickedEvent;
            label.QueueFree();
        }

        _playerAvaiablePiecesLabel.Clear();
        _selectedPieceTypeLabel = null;
        _canvas.Hide();
    }

    private PieceAvaiableTypeLabel CreateLabelForType(PieceType pieceType, int amount)
    {
        var newPieceLabel = _playerPieceLabel.Instantiate<PieceAvaiableTypeLabel>();
        _playerAvaiablePiecesLabel[pieceType] = newPieceLabel;
        _vBoxLabelContainer.AddChild(newPieceLabel);
        
        newPieceLabel.PopulateLabel(pieceType, amount);
        newPieceLabel.Clicked += HandleClickedEvent;

        return newPieceLabel;
    }

    private void HandleClickedEvent(PieceAvaiableTypeLabel label)
    {
        foreach (var pieceAvaiableTypeLabel in _playerAvaiablePiecesLabel)
        {
            pieceAvaiableTypeLabel.Value.Deselect();
        }
        
        _selectedPieceTypeLabel = label;
        _playerAvaiablePiecesLabel[label.PieceType].Select();
    }
    
    private void HandlePressedBtnEvent()
    {
        _playerPiecePlacer.Disable();
    }
}