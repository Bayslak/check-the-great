using System;
using CheckTheGreat.AI.Evaluation;
using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules;
using Godot;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class GameManager : Node
{
    [Export] private BoardManager _boardManager;
    [Export] private PieceManager _pieceManager;
    [Export] private TurnManager _turnManager;
    [Export] private EndGamePanel _endGamePanel;

    public Action<GameState> GameStateChanged;
    public GameState CurrentGameState;
    
    [Export] private PlayerPiecePlacer _playerPiecePlacer;

    private Level _currentLevel;

    public MatchFacade Match;
    public MatchSettings MatchSettings;
    
    public override void _Ready()
    {
        _endGamePanel.RestartRequested += HandleRestartRequested;
        _pieceManager.PiecesInitialized += HandlePiecesInitialized;
        
        CurrentGameState = GameState.Initialization;
        EnterState(CurrentGameState);
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        _endGamePanel.RestartRequested -= HandleRestartRequested;
        _pieceManager.PiecesInitialized -= HandlePiecesInitialized;
    }

    private void ChangeGameState(GameState newState) 
    {
        if (newState == CurrentGameState) return;
        
        ExitState(CurrentGameState);
        CurrentGameState = newState;
        EnterState(newState);
        
        GameStateChanged?.Invoke(newState);
    }
    
    private void EnterState(GameState enteredState)
    {
        switch (enteredState)
        {
            case GameState.Initialization:
                StartLevel();
                ChangeGameState(GameState.PiecesPlacement);
                break;
            case GameState.PiecesPlacement:
                _pieceManager.InitializePieces(_currentLevel);
                //_playerPiecePlacer.Enable(2, _currentLevel.StartingTiles);
                //_boardManager.HighlightStartingTiles(_currentLevel.StartingTiles);
                break;
            case GameState.Level:
                _turnManager.Enable(this, _boardManager, _pieceManager);
                break;
            case GameState.GameOver:
                var gameOutcome = Match.GetStatus().Outcome.Winner;
                EndTheGame(gameOutcome);
                break;
        }
        
        GD.Print("Entered state: " + enteredState);
    }

    private void HandlePiecesInitialized()
    {
        ChangeGameState(GameState.Level);
    }

    private void ExitState(GameState exitedState)
    {
        switch (exitedState)
        {
            case GameState.PiecesPlacement:
                //_boardManager.DeHighlightTiles();
                //_playerPiecePlacer.Disable();
                break;
            case GameState.Level:
                _turnManager.Disable();
                break;
        }
    }
    
    private void StartLevel()
    {
        var gameState = InitialPositionFactory.CreateStandard();
        var gameLevel = Level.LoadFromGameState(gameState);
        
        MatchSettings = new MatchSettings(
            WhiteController: ControllerType.Human,
            BlackController: ControllerType.Cpu);

        var rules = new GameRulesFacade();
        var settings = new MatchSettings(
            WhiteController: ControllerType.Human,
            BlackController: ControllerType.Cpu);
        
        Match = new MatchFacade(
            gameState,
            rules,
            settings,
            whiteAi: new MinimaxAi(rules, new Evaluator()),
            blackAi: new MinimaxAi(rules, new Evaluator()));
        
        //string levelJson = File.ReadAllText("resources/level_test.json");
        //var level = Level.LoadFromJson(levelJson);
        _currentLevel = gameLevel;
        
        _boardManager.InitializeBoard(_currentLevel);
        //_pieceManager.InitializePieces(level);
    }

    public void PlayerPiecePlacerDisabled()
    {
        ChangeGameState(GameState.Level);
    }

    public void UseMoveResult(TurnResultDto turnMoveResult)
    {
        var fromPosition = new CellPosition(turnMoveResult.Move.From.X + 1, turnMoveResult.Move.From.Y + 1);
        var toPosition = new CellPosition(turnMoveResult.Move.To.X + 1, turnMoveResult.Move.To.Y + 1);

        foreach (var boardChangeDto in turnMoveResult.Changes)
        {
            switch (boardChangeDto.Kind)
            {
                case BoardChangeKind.Moved: 
                    _pieceManager.MovePiece(fromPosition, toPosition);
                    break;
                case BoardChangeKind.Captured:
                    //_pieceManager.MovePieceOrCapture(fromPosition, toPosition);
                    _pieceManager.CaptureAPiece(toPosition); // we should give the position of the piece to capture
                    break;
                case BoardChangeKind.Promoted:
                    //not implemented yet
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        // switch (turnMoveResult.Move.Kind)
        // {
        //     case MoveKind.Normal:
        //     case MoveKind.DoubleStep:
        //         _pieceManager.MovePiece(fromPosition, toPosition);
        //         break;
        //     case MoveKind.Capture:
        //         _pieceManager.MovePieceOrCapture(fromPosition, toPosition);
        //         break;
        //     case MoveKind.EnPassant:
        //     case MoveKind.Castling:
        //     case MoveKind.Promotion:
        //     default:
        //         GD.PrintErr($"Unknown move mode: {turnMoveResult.Move.Kind}. Rotty or Bay didn't implemented it.");
        //         break;
        // }

        // Check game outcome now?
        var gameOutcome = Match.GetStatus().Outcome;

        if (gameOutcome.IsOver)
        {
            ChangeGameState(GameState.GameOver);
        }
        else
        {
            _turnManager.AdvanceTurn();
        }
    }

    private void EndTheGame(Side? gameOutcome)
    {
        _endGamePanel.ShowEndGameLabel(gameOutcome);
    }

    private void HandleRestartRequested()
    {
        ChangeGameState(GameState.Initialization);
    }
}