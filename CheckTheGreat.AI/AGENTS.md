# CheckTheGreat.AI – Agent Instructions

## Responsibility
Move selection and static position evaluation. Depends only on `CheckTheGreat.Domain`.

## Search (`Search/`)
- `IMoveSelector`: abstraction consumed by `Application` so `MatchFacade` can be unit-tested with Moq.
- `MinimaxAi`: implements `IMoveSelector` using **negamax with alpha-beta pruning** and iterative deepening (`SearchOptions`: `MaxDepth`, `MaxNodes`), taking `IGameRulesFacade` and `IEvaluator`.
  - Keep `ChooseMove` stateless and thread-safe (it runs on a background thread via `Task.Run`).
  - Inside the search tree, always call `rules.Execute(state, move)` (no re-validation) and `rules.GetOutcome(state, moves)` (reusing already generated legal moves).
  - Terminal scores are relative to the side to move and depth-adjusted (`MateScore - ply`) so faster checkmates are preferred.
  - Respect `CancellationToken` (throws `OperationCanceledException`) and `MaxNodes` (returns the best move from the last completed depth).

## Evaluation (`Evaluation/`)
- `IEvaluator.Evaluate(GameState)` must return a **finite** `float` **relative to `state.SideToMove`** (positive = advantage for the side to move, negative = disadvantage).
- `Evaluator` scores material (by `Piece.Type`), basic positional heuristics (board-size aware), and pseudo-legal mobility from `Piece.Patterns`.
- When adding new `PieceType` values or power-ups, update `Evaluator` accordingly so `GetPieceValue` does not throw.
