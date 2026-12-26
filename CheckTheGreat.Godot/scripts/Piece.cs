using Godot;
using Side = CheckTheGreat.Domain.Matches.Side;

namespace CheckTheGreat.Godot.scripts;

public partial class Piece : Node2D
{
    public int Id { get; set; } // maybe better private setter
    private Sprite2D _sprite2D;

    [Export] public Side House;

    public void SetSprite(Texture2D texture2d)
    {
        _sprite2D ??= GetNode<Sprite2D>("Sprite2D");
        _sprite2D.SetTexture(texture2d);
    }

    public void SetHouse(Side pieceHouse)
    {
        House = pieceHouse;
    }
}