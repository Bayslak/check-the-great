using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules.Outcome;
using CheckTheGreat.Domain.Rules.Special;

namespace CheckTheGreat.Domain.Rules;

public sealed record RuleSet(
    IMoveGenerator Generator,
    ILegalMoveFilter LegalFilter,
    IMoveExecutor Executor,
    IAttackDetector Attacks,
    IOutcomeEvaluator Outcome)
{
    public static RuleSet Standard(int maxMovesCount = 200, IPieceFactory? pieceFactory = null)
    {
        var attackDetector = new AttackDetector();
        var promotion = new PromotionRule(pieceFactory ?? new StandardPieceFactory());
        ISpecialMoveRule[] specialRules = [new CastlingRule(attackDetector), new EnPassantRule()];

        var executor = new MoveExecutor(specialRules, promotion);
        var drawRules = new IDrawRule[] { new StalemateRule(), new MoveLimitRule(maxMovesCount) };

        return new RuleSet(
            new MoveGenerator(specialRules, promotion),
            new LegalMoveFilter(executor, attackDetector),
            executor,
            attackDetector,
            new OutcomeEvaluator(attackDetector, drawRules));
    }
}
