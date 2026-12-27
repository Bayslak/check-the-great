using CheckTheGreat.Domain.Board;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;

namespace CheckTheGreat.AI.Evaluation;

public sealed class Evaluator : IEvaluator
{
    public float Evaluate(GameState state)
    {
        float score = 0;

        foreach (var (square, piece) in state.Pieces)
        {
            var pieceValue = GetPieceValue(piece);
            var positionBonus = GetPositionBonus(state, square, piece);
            var mobility = CountMobility(state, square, piece) * 2;

            var pieceScore = pieceValue + positionBonus + mobility;

            score += piece.Owner == state.SideToMove ? pieceScore : -pieceScore;
        }

        return score;
    }

    private static int CountMobility(GameState state, Square square, Piece piece)
    {
        var count = 0;
        var patterns = piece.Patterns;

        for (var i = 0; i < patterns.Count; i++)
        {
            foreach (var _ in patterns[i].GetMoves(state, square, piece))
                count++;
        }

        return count;
    }

    private static float GetPieceValue(Piece piece) => piece.Type switch
    {
        PieceType.Pawn => 100,
        PieceType.Knight => 320,
        PieceType.Bishop => 330,
        PieceType.Rook => 500,
        PieceType.Queen => 900,
        PieceType.King => 0,
        _ => throw new NotSupportedException($"Missing value for {piece.Type}.")
    };

    private static float GetPositionBonus(GameState state, Square square, Piece piece)
    {
        switch (piece.Type)
        {
            case PieceType.Pawn:
            {
                var advancement = piece.Owner == Side.White
                    ? square.Y - 1
                    : state.Board.Height - 2 - square.Y;

                return Math.Max(0, advancement) * 5;
            }
            case PieceType.Knight or PieceType.Bishop:
            {
                var centerX = (state.Board.Width - 1) / 2f;
                var centerY = (state.Board.Height - 1) / 2f;

                var distance =
                    Math.Abs(square.X - centerX) +
                    Math.Abs(square.Y - centerY);

                var maxDistance = centerX + centerY;

                return (maxDistance - distance) * 4;
            }
            default:
                return 0;
        }
    }
}
