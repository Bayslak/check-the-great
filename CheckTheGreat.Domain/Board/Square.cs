namespace CheckTheGreat.Domain.Board;

public readonly record struct Square(int X, int Y)
{
    public Square Offset(int dx, int dy) => new(X + dx, Y + dy);
}
