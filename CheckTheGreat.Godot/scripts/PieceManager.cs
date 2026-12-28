using System;
using System.Collections.Generic;
using System.Linq;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Pieces;
using Godot;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class PieceManager : Node
{
    [Export] private PackedScene _piecePrefab;
    [Export] private Texture2D _blackPawn, _blackKnight, _blackBishop, _blackRook, _blackQueen, _blackKing;
    [Export] private Texture2D _whitePawn, _whiteKnight, _whiteBishop, _whiteRook, _whiteQueen, _whiteKing;
    public readonly Dictionary<CellPosition, Piece> Pieces = [];

    [Export] public BoardManager BoardManager;

    public event Action PiecesInitialized;
    
    public void SetBoardManager(BoardManager boardManager)
    {
        BoardManager = boardManager;
    }

    public void SpawnPawn(int id, CellPosition startingPosition, PieceType pieceType, Side pieceHouse)
    {
        var pawnSpawned = _piecePrefab.Instantiate<Piece>();
        pawnSpawned.Id = id;
        pawnSpawned.Type = pieceType;
        
        AddChild(pawnSpawned);

        var texture2d = GuessTexture(pieceType, pieceHouse);
        pawnSpawned.SetSprite(texture2d);
        pawnSpawned.SetHouse(pieceHouse);
        
        var cell = BoardManager.GetCellByPosition(startingPosition);
        
        pawnSpawned.Position = cell.GlobalPosition;
        Pieces.Add(startingPosition, pawnSpawned);
    }

    private Texture2D GuessTexture(PieceType pieceType, Side pieceHouse)
    {
        switch (pieceType)
        {
            case PieceType.Pawn:
                switch (pieceHouse)
                {
                    case Side.Black:
                        return _blackPawn;
                    case Side.White:
                        return _whitePawn;
                }
                break;
            case PieceType.Bishop:
                switch (pieceHouse)
                {
                    case Side.Black:
                        return _blackBishop;
                    case Side.White:
                        return _whiteBishop;
                }
                break;
            case PieceType.Knight:
                switch (pieceHouse)
                {
                    case Side.Black:
                        return _blackKnight;
                    case Side.White:
                        return _whiteKnight;
                }
                break;
            case PieceType.Rook:
                switch (pieceHouse)
                {
                    case Side.Black:
                        return _blackRook;
                    case Side.White:
                        return _whiteRook;
                }
                break;
            case PieceType.Queen:
                switch (pieceHouse)
                {
                    case Side.Black:
                        return _blackQueen;
                    case Side.White:
                        return _whiteQueen;
                }
                break;
            case PieceType.King:
                switch (pieceHouse)
                {
                    case Side.Black:
                        return _blackKing;
                    case Side.White:
                        return _whiteKing;
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(pieceType), pieceType, null);
        }
        return null;
    }

    public void InitializePieces(Level level, GameStateDto gameStateDto)
    {
        if (Pieces.Count != 0)
        {
            foreach (var keyValuePair in Pieces)
            {
                keyValuePair.Value.QueueFree();
            }
            
            Pieces.Clear();
        }

        var enemies = gameStateDto.Pieces.Where(kvp => kvp.Value.Owner == Side.Black);
        var friendlies = gameStateDto.Pieces.Where(kvp => kvp.Value.Owner == Side.White);
        
        foreach (var enemyDto in enemies)
        {
            SpawnPawn(enemyDto.Value.Id, CellPosition.FromSquareDto(enemyDto.Key), enemyDto.Value.Type, Side.Black);
        }

        // To rethink when outside simple chess
        foreach (var friendlyDto in friendlies)
        {
            SpawnPawn(friendlyDto.Value.Id, CellPosition.FromSquareDto(friendlyDto.Key), friendlyDto.Value.Type, Side.White);
        }
        
        PiecesInitialized?.Invoke();
    }

    public void MovePiece(int pieceId, CellPosition fromPosition, CellPosition toPosition)
    {
        var cellToMoveTo = BoardManager.GetCellByPosition(toPosition);
        var pieceMoving = Pieces.FirstOrDefault(kvp => kvp.Value.Id == pieceId).Value;

        if (pieceMoving == null)
        {
            GD.PrintErr($"No pieces with id: {pieceId}");
            return;
        }
        
        pieceMoving.GlobalPosition = cellToMoveTo.GlobalPosition;
        
        Pieces.Remove(fromPosition);
        Pieces.Add(toPosition, pieceMoving);
    }

    public void CaptureAPiece(int pieceId, CellPosition piecePosition)
    {
        var pieceCaptured = Pieces.FirstOrDefault(kvp => kvp.Value.Id == pieceId).Value;

        if (pieceCaptured == null)
            return;

        Pieces.Remove(piecePosition);
        pieceCaptured.QueueFree();
    }

    public void PromotePiece(int pieceId, PieceType? newType)
    {
        var promotedPiece = Pieces.Values.FirstOrDefault(p => p.Id == pieceId);

        if (promotedPiece == null)
            return;

        promotedPiece.SetSprite(GuessTexture(newType ?? PieceType.Queen, promotedPiece.House));
    }
}