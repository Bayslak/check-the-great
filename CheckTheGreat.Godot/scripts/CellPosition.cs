using CheckTheGreat.Application.Matches.Dtos;

namespace CheckTheGreat.Godot.scripts;

public readonly record struct CellPosition(int Col, int Row)
{
    public string ToJson()
    {
        return $"{Col},{Row}";
    }

    public static CellPosition FromJson(string json)
    {
        string[] positions = json.Split(',');
        return new CellPosition(int.Parse(positions[0]), int.Parse(positions[1]));
    }

    public static CellPosition FromSquareDto(SquareDto square)
    {
        return new CellPosition(int.Parse(square.X.ToString()) + 1, int.Parse(square.Y.ToString()) + 1);
    }
}