using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.Application.Matches;

public static class InitialPositionFactory
{
    public static GameState CreateStandard(IPieceFactory? pieceFactory = null)
    {
        var factory = pieceFactory ?? new StandardPieceFactory();
        var board = new Board(8, 8);
        var pieces = new Dictionary<Square, Piece>();
        var id = 1;

        AddSide(Side.White, backRank: 0, pawnRank: 1);
        AddSide(Side.Black, backRank: 7, pawnRank: 6);

        return new GameState(board, pieces, Side.White);

        void AddSide(Side side, int backRank, int pawnRank)
        {
            pieces.Add(new Square(0, backRank), factory.Create(PieceType.Rook, id++, side));
            pieces.Add(new Square(1, backRank), factory.Create(PieceType.Knight, id++, side));
            pieces.Add(new Square(2, backRank), factory.Create(PieceType.Bishop, id++, side));
            pieces.Add(new Square(3, backRank), factory.Create(PieceType.Queen, id++, side));
            pieces.Add(new Square(4, backRank), factory.Create(PieceType.King, id++, side));
            pieces.Add(new Square(5, backRank), factory.Create(PieceType.Bishop, id++, side));
            pieces.Add(new Square(6, backRank), factory.Create(PieceType.Knight, id++, side));
            pieces.Add(new Square(7, backRank), factory.Create(PieceType.Rook, id++, side));

            for (var x = 0; x < 8; x++)
                pieces.Add(new Square(x, pawnRank), factory.Create(PieceType.Pawn, id++, side));
        }
    }
}
