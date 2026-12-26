using CheckTheGreat.AI.Evaluation;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Rules;

namespace CheckTheGreat.AI.Search;

/// <summary>
/// Negamax with alpha-beta pruning and iterative deepening.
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

        var search = new SearchContext(rules, evaluator, options, cancellationToken);
        var best = new SearchResult(moves[0], float.NaN, 0, 0);

        for (var depth = 1; depth <= options.MaxDepth; depth++)
        {
            try
            {
                var (move, score) = search.Root(state, moves, depth);
                best = new SearchResult(move, score, depth, search.Nodes);
            }
            catch (NodeBudgetExceededException)
            {
                break;
            }
        }

        return best with { VisitedNodes = search.Nodes };
    }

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

        public (Move Move, float Score) Root(GameState state, IReadOnlyList<Move> moves, int depth)
        {
            var alpha = float.NegativeInfinity;
            var beta = float.PositiveInfinity;
            var best = float.NegativeInfinity;
            var chosen = moves[0];

            foreach (var move in moves)
            {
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

            var moves = rules.GetLegalMoves(state);
            var outcome = rules.GetOutcome(state, moves);

            if (outcome.IsOver)
                return TerminalScore(outcome, state.SideToMove, ply);

            if (depth == 0)
                return EvaluateLeaf(state);

            var best = float.NegativeInfinity;

            foreach (var move in moves)
            {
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
