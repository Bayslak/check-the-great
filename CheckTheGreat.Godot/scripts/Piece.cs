using CheckTheGreat.Domain.Pieces;
using Godot;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class Piece : Node2D
{
    public int Id { get; set; } // maybe better private setter
    public PieceType Type { get; set; }
    public Sprite2D Sprite2D;

    [Export] public Side House;

    public void SetSprite(Texture2D texture2d)
    {
        Sprite2D ??= GetNode<Sprite2D>("Sprite2D");
        Sprite2D.SetTexture(texture2d);
    }

    public void SetHouse(Side pieceHouse)
    {
        House = pieceHouse;
    }
}