using CheckTheGreat.Godot.scripts;
using Godot;

public partial class RightBattlePanel : CanvasLayer
{
    [Export] private Label _pieceNameLabel;
    [Export] private TextureRect _pieceTextureRect;
    [Export] private Label _piecePerkLabel;
    
    [Export] private TurnManager _turnManager;

    [Export] private Button _giveUpBtn;

    public override void _Ready()
    {
        _turnManager.PieceSelected += HandlePieceSelectedEvent;
        _turnManager.TurnAdvanced += HandleTurnAdvancedEvent;

        _giveUpBtn.Pressed += HandleGiveUpBtnPressedEvent;
        
        this.Visible = false;
    }

    private void HandleTurnAdvancedEvent(Turn turn)
    {
        ClearPieceSelection();
    }

    private void HandlePieceSelectedEvent(Piece piece)
    {
        _pieceNameLabel.Text = piece.Type.ToString().ToUpperInvariant();
        _pieceTextureRect.Texture = piece.Sprite2D.Texture;
        _piecePerkLabel.Text = "THERE SHOULD BE PERKS HERE.";
    }

    private void HandleGiveUpBtnPressedEvent()
    {
        GD.PrintErr("Ahahahah");
    }

    private void ClearPieceSelection()
    {
        _pieceNameLabel.Text = "";
        _pieceTextureRect.Texture = null;
        _piecePerkLabel.Text = ""; 
    }
    
    public void Enable()
    {
        this.Visible = true;
        ClearPieceSelection();
    }

    public void Disable()
    {
        this.Visible = false;
        ClearPieceSelection();
    }
}
