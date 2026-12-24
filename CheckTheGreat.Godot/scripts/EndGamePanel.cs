using Godot;
using System;
using CheckTheGreat.Domain.Matches;

public partial class EndGamePanel : Node2D
{
    private CanvasLayer _canvasLayer;
    [Export] private Label _endGameLabel;
    
    [Export] private Button _restartButton;
    [Signal] public delegate void RestartRequestedEventHandler();

    public override void _Ready()
    {
        base._Ready();
        
        _endGameLabel.Text = string.Empty;
        _restartButton.Pressed += HandleButtonRestartPressed;
        
        this.Visible = false;
        
        _endGameLabel.Visible = false;
        _restartButton.Visible = false;
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        _restartButton.Pressed -= HandleButtonRestartPressed;
    }

    public void ShowEndGameLabel(GameOutcome gameOutcome)
    {
        switch (gameOutcome)
        {
            case GameOutcome.Ongoing:
                GD.PrintErr("This should never happen. We are showing the end_game_label while the game is ongoing.");
                break;
            case GameOutcome.HumanWin:
                _endGameLabel.Text = "You Win!";
                break;
            case GameOutcome.ComputerWin:
                _endGameLabel.Text = "You Lost!";
                break;
            case GameOutcome.Draw:
                _endGameLabel.Text = "Draw!";
                break;
        }
        
        this.Visible = true;
        
        _endGameLabel.Visible = true;
        _restartButton.Visible = true;
    }

    private void HandleButtonRestartPressed()
    {
        EmitSignal(SignalName.RestartRequested);
        _endGameLabel.Text = string.Empty;
        
        this.Visible = false;
        
        _endGameLabel.Visible = false;
        _restartButton.Visible = false;
    }
    
}