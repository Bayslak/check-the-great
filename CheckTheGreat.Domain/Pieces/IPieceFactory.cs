using CheckTheGreat.Domain.Matches;

namespace CheckTheGreat.Domain.Pieces;

public interface IPieceFactory
{
    Piece Create(PieceType type, int id, Side owner);
}
