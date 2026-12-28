using System;
using System.IO;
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
    
    [Export] private TopBattlePanel _topBattlePanel;
    [Export] private RightBattlePanel _rightBattlePanel;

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
                ChangeGameState(GameState.PiecesInitialization);
                break;
            case GameState.PiecesInitialization:
                _pieceManager.InitializePieces(_currentLevel, Match.GetState());
                break;
            case GameState.PiecesPlacement:
                _playerPiecePlacer.Enable(_currentLevel.StartingTiles, _currentLevel.Friendlies);
                _boardManager.HighlightStartingTiles(_currentLevel.StartingTiles);
                break;
            case GameState.Level:
                _turnManager.Enable(this, _boardManager, _pieceManager);
                _topBattlePanel.Enable();
                _rightBattlePanel.Enable();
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
        ChangeGameState(GameState.PiecesPlacement);
    }

    private void ExitState(GameState exitedState)
    {
        switch (exitedState)
        {
            case GameState.PiecesPlacement:
                _boardManager.DeHighlightTiles();
                //_playerPiecePlacer.Disable();
                break;
            case GameState.Level:
                _turnManager.Disable();
                _topBattlePanel.Disable();
                _rightBattlePanel.Disable();
                break;
        }
    }
    
    private void StartLevel()
    {
        string levelJson = File.ReadAllText("resources/level_1_first_steps.json");
        var level = Level.LoadFromJson(levelJson);

        var gameState = Level.GenerateGameStateFromLevel(level);
        //var gameState = InitialPositionFactory.CreateStandard();
        //var gameLevel = Level.LoadFromGameState(gameState);
        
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
        
        _currentLevel = level;
        _boardManager.InitializeBoard(_currentLevel);
        //_pieceManager.InitializePieces(level);
    }

    public void PlayerPiecePlacerDisabled()
    {
        ChangeGameState(GameState.Level);
    }

    public void UseMoveResult(TurnResultDto turnMoveResult)
    {
        foreach (var change in turnMoveResult.Changes)
        {
            var from = CellPosition.FromSquareDto(change.From);
            var to = CellPosition.FromSquareDto(change.To);

            switch (change.Kind)
            {
                case BoardChangeKind.Moved:
                    _pieceManager.MovePiece(change.PieceId, from, to);
                    break;
                case BoardChangeKind.Captured:
                    _pieceManager.CaptureAPiece(change.PieceId, from);
                    break;
                case BoardChangeKind.Promoted:
                    _pieceManager.PromotePiece(change.PieceId, change.NewType);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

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