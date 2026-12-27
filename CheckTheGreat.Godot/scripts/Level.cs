using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Godot.scripts;

public class Level
{
    [JsonPropertyName("name")] public string LevelName { get; set; }
    [JsonPropertyName("board_rows")] public int Rows { get; set; }
    [JsonPropertyName("board_columns")] public int Columns { get; set; }
    [JsonPropertyName("empty_tiles")] public string[] EmptyTilesJson { get; set; } = [];
    [JsonPropertyName("starting_tiles")] public string[] StartingTilesJson { get; set; } = [];
    [JsonPropertyName("enemies")] public PieceInitialization[] Enemies { get; set; } = [];
    [JsonPropertyName("friendlies")] public PieceInitialization[] Friendlies { get; set; } = [];
    
    [JsonIgnore]
    public HashSet<CellPosition> EmptyTiles;
    
    [JsonIgnore]
    public HashSet<CellPosition> StartingTiles;

    public string ToJson()
    {
        EmptyTilesJson = EmptyTiles.Select(et => et.ToJson()).ToArray();
        StartingTilesJson = StartingTiles.Select(et => et.ToJson()).ToArray();
        return JsonSerializer.Serialize(this);
    }

    public static Level LoadFromJson(string json)
    {
        var level = JsonSerializer.Deserialize<Level>(json);
        level.SetEmptyTilesFromJson();
        level.SetStartingTilesFromJson();
        return level;
    }

    private void SetEmptyTilesFromJson()
    {
        EmptyTiles = EmptyTilesJson.Select(CellPosition.FromJson).ToHashSet();
    }

    private void SetStartingTilesFromJson()
    {
        StartingTiles = StartingTilesJson.Select(CellPosition.FromJson).ToHashSet();
    }

    public static Level LoadFromGameState(Domain.Matches.GameState gameState)
    {
        var enemies = new List<PieceInitialization>();
        var friendlies = new List<PieceInitialization>();
        
        foreach (var kvp in gameState.Pieces)
        {
            var startingPositionJson = $"{kvp.Key.X + 1},{kvp.Key.Y + 1}";
            var pieceInitialization = new PieceInitialization()
            {
                Id = kvp.Value.Id.ToString(),
                PieceTypeJson = kvp.Value.Type.ToString(),
                StartingPositionJson = startingPositionJson
            };

            if (kvp.Value.Owner == Side.Black)
                enemies.Add(pieceInitialization);
            else
                friendlies.Add(pieceInitialization);
        }
        
        var level = new Level()
        {
            LevelName = "Hello",
            Columns = gameState.Board.Width,
            Rows = gameState.Board.Height,
            Enemies = [.. enemies],
            Friendlies = [.. friendlies],
            StartingTilesJson = [],
            EmptyTilesJson = []
        };
        
        level.SetEmptyTilesFromJson();
        level.SetStartingTilesFromJson();

        return level;
    }

    public static Domain.Matches.GameState GenerateGameStateFromLevel(Level level)
    {
        var holes = level.EmptyTiles.Select(emptyTile => new Square(emptyTile.Col - 1, emptyTile.Row - 1)).ToList();

        var factory = new StandardPieceFactory();
        var board = new Domain.Board.Board(level.Columns, level.Rows, holes);
        var pieces = new Dictionary<Square, Domain.Pieces.Piece>();
        var id = 1;

        foreach (var enemy in level.Enemies)
        {
            pieces.Add(new Square(enemy.StartingPosition.Col - 1, enemy.StartingPosition.Row - 1), factory.Create(enemy.PieceType, id++, Side.Black));
        }
        
        return new Domain.Matches.GameState(board, pieces, Side.White);
    }
}