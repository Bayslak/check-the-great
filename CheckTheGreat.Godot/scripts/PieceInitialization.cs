using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Godot.scripts;

public class PieceInitialization
{
    [JsonPropertyName("id")] public string Id { get; set; } = Guid.NewGuid().ToString();
    [JsonPropertyName("piece_type")] public string PieceTypeJson { get; set; }
    [JsonIgnore] public PieceType PieceType => Enum.Parse<PieceType>(PieceTypeJson);
    [JsonPropertyName("starting_position")] public string StartingPositionJson { get; set; }
    
    [JsonIgnore]
    public CellPosition StartingPosition => CellPosition.FromJson(StartingPositionJson);
    
    public string ToJson()
    {
        return $"{StartingPosition.Col},{StartingPosition.Row}";
    }

    public static PieceInitialization FromJson(string json)
    {
        var enemyInitialization = JsonSerializer.Deserialize<PieceInitialization>(json);
        return enemyInitialization;
    }
}