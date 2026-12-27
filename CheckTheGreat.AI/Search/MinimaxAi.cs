using CheckTheGreat.AI.Evaluation;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;

namespace CheckTheGreat.AI.Search;

/// <summary>
/// Negamax with alpha-beta pruning, move ordering, and iterative deepening.
/// Cancellation throws <see cref="OperationCanceledException"/>; an exhausted node budget returns the last completed depth.
/// </summary>
public sealed class MinimaxAi(IGameRulesFacade rules, IEvaluator evaluator) : IMoveSelector
{
    private const float MateScore = 1_000_000f;

    public SearchResult ChooseMove(GameState state, SearchOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new SearchOptions();
        if (options.MaxDepth < 1 || options.MaxDepth > 64 || options.MaxNodes < 1)
            throw new ArgumentOutOfRangeException(nameof(options));

        cancellationToken.ThrowIfCancellationRequested();

        var moves = rules.GetLegalMoves(state);
        var outcome = rules.GetOutcome(state, moves);

        if (outcome.IsOver)
            return new SearchResult(null, TerminalScore(outcome, state.SideToMove, 0), 0, 0);

        var orderedRootMoves = OrderMoves(state, moves, pvMove: null);
        var search = new SearchContext(rules, evaluator, options, cancellationToken);
        var best = new SearchResult(orderedRootMoves[0], float.NaN, 0, 0);

        for (var depth = 1; depth <= options.MaxDepth; depth++)
        {
            try
            {
                if (best.Move is { } pvMove)
                    PromotePvMove(orderedRootMoves, pvMove);

                var (move, score) = search.Root(state, orderedRootMoves, depth);
                best = new SearchResult(move, score, depth, search.Nodes);
            }
            catch (NodeBudgetExceededException)
            {
                break;
            }
        }

        return best with { VisitedNodes = search.Nodes };
    }

    private static Move[] OrderMoves(GameState state, IReadOnlyList<Move> moves, Move? pvMove)
    {
        var count = moves.Count;
        var ordered = new Move[count];
        var scores = new int[count];

        for (var i = 0; i < count; i++)
        {
            var move = moves[i];
            ordered[i] = move;
            scores[i] = pvMove is { } pv && move == pv
                ? int.MaxValue
                : ScoreMove(state, move);
        }

        Array.Sort(scores, ordered);
        Array.Reverse(ordered);
        return ordered;
    }

    private static void PromotePvMove(Move[] moves, Move pvMove)
    {
        var index = Array.IndexOf(moves, pvMove);
        if (index <= 0)
            return;

        for (var i = index; i > 0; i--)
            moves[i] = moves[i - 1];

        moves[0] = pvMove;
    }

    private static int ScoreMove(GameState state, Move move)
    {
        var score = 0;

        if (move.Is(MoveKind.Capture))
        {
            var victim = state.PieceAt(move.To);
            var attacker = state.PieceAt(move.From);
            var victimValue = victim is not null ? PieceOrderValue(victim.Type) : PieceOrderValue(PieceType.Pawn);
            var attackerValue = attacker is not null ? PieceOrderValue(attacker.Type) : 0;
            score += 10_000 + victimValue * 10 - attackerValue;
        }

        if (move.Promotion is { } promotion)
            score += 9_000 + PieceOrderValue(promotion);

        return score;
    }

    private static int PieceOrderValue(PieceType type) => type switch
    {
        PieceType.Pawn => 100,
        PieceType.Knight => 320,
        PieceType.Bishop => 330,
        PieceType.Rook => 500,
        PieceType.Queen => 900,
        PieceType.King => 10_000,
        _ => 100
    };

    private static float TerminalScore(MatchOutcome outcome, Side sideToMove, int ply)
    {
        if (outcome.Winner is not { } winner)
            return 0;

        var mate = MateScore - ply;
        return winner == sideToMove ? mate : -mate;
    }

    private sealed class NodeBudgetExceededException : Exception;

    private sealed class SearchContext(
        IGameRulesFacade rules,
        IEvaluator evaluator,
        SearchOptions options,
        CancellationToken token)
    {
        public long Nodes { get; private set; }

        public (Move Move, float Score) Root(GameState state, Move[] moves, int depth)
        {
            var alpha = float.NegativeInfinity;
            var beta = float.PositiveInfinity;
            var best = float.NegativeInfinity;
            var chosen = moves[0];

            for (var i = 0; i < moves.Length; i++)
            {
                var move = moves[i];
                var score = -Search(rules.Execute(state, move).StateAfter, depth - 1, -beta, -alpha, 1);

                if (score > best)
                {
                    best = score;
                    chosen = move;
                }

                alpha = Math.Max(alpha, best);
            }

            return (chosen, best);
        }

        private float Search(GameState state, int depth, float alpha, float beta, int ply)
        {
            token.ThrowIfCancellationRequested();
            if (Nodes >= options.MaxNodes)
                throw new NodeBudgetExceededException();

            Nodes++;

            if (depth == 0)
                return EvaluateLeaf(state);

            var moves = rules.GetLegalMoves(state);
            var outcome = rules.GetOutcome(state, moves);

            if (outcome.IsOver)
                return TerminalScore(outcome, state.SideToMove, ply);

            var ordered = moves.Count > 1 ? OrderMoves(state, moves, pvMove: null) : null;
            var count = moves.Count;
            var best = float.NegativeInfinity;

            for (var i = 0; i < count; i++)
            {
                var move = ordered is not null ? ordered[i] : moves[i];
                var score = -Search(rules.Execute(state, move).StateAfter, depth - 1, -beta, -alpha, ply + 1);

                best = Math.Max(best, score);
                alpha = Math.Max(alpha, score);

                if (alpha >= beta)
                    break;
            }

            return best;
        }

        private float EvaluateLeaf(GameState state)
        {
            var value = evaluator.Evaluate(state);

            if (float.IsNaN(value) || float.IsInfinity(value))
                throw new InvalidOperationException("The evaluator must return a finite value.");

            return value;
        }
    }
}
