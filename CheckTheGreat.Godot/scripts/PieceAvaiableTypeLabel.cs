using Godot;
using CheckTheGreat.Domain.Pieces;

public partial class PieceAvaiableTypeLabel : HBoxContainer
{
    [Export] private Label _label;
    public bool IsSelected;
    public PieceType PieceType;
    public int Amount;

    [Signal] public delegate void ClickedEventHandler(PieceAvaiableTypeLabel label);

    private readonly StyleBoxFlat _selectedStyle = new()
    {
        BgColor = Colors.DarkGoldenrod
    };
    
    public PieceAvaiableTypeLabel() { }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            EmitSignal(SignalName.Clicked, this);
            AcceptEvent();
        }
    }

    public void PopulateLabel(PieceType pieceType, int amount, bool isSelected = false)
    {
        PieceType = pieceType;
        Amount = amount;
        IsSelected = isSelected;
        UpdateLabel();
    }

    public void UpdateLabel()
    {
        _label.Text = PieceType + " - " +  Amount;
    }

    public void Select()
    {
        IsSelected = true;
        _label.AddThemeStyleboxOverride("normal", _selectedStyle);
    }

    public void Deselect()
    {
        IsSelected = false;
        _label.RemoveThemeStyleboxOverride("normal");
    }
}
