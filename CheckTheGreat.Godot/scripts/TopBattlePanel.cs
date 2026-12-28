using System;
using Godot;
using CheckTheGreat.Godot.scripts;

public partial class TopBattlePanel : CanvasLayer
{
    [Export] private Label _turnLabel;
    [Export] private TurnManager _turnManager;
    
    public override void _Ready()
    {
        _turnManager.TurnAdvanced += HandleTurnAdvancedEvent;
        this.Visible = false;
    }

    private void HandleTurnAdvancedEvent(Turn turn)
    {
        _turnLabel.Text = TurnToString(turn);
    }

    private string TurnToString(Turn turn)
    {
        switch (turn)
        {
            case Turn.None:
                break;
            case Turn.Human:
                return "YOUR TURN";
            case Turn.Cpu:
                return "ENEMY TURN";
            default:
                throw new ArgumentOutOfRangeException(nameof(turn), turn, null);
        }

        return "";
    }


    public void Enable(Turn? turn= null)
    {
        this.Visible = true;
        _turnLabel.Text = turn != null ? TurnToString(turn.Value) : "YOUR TURN";
    }

    public void Disable()
    {
        _turnLabel.Text = "";
        this.Visible = false;
    }
}
