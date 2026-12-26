# CheckTheGreat.Domain – Agent Instructions

## Responsibility
Pure, immutable domain model and chess-variant rules. Must not depend on `AI`, `Application`, or `Godot`.

## Core Model
- `Match` (`Matches/Match.cs`): aggregate root holding the ordered list of `GameState` snapshots (`GameStates`, `CurrentGameState`). Enforces invariants on `AddGameState` (non-null `LastMove`, alternating `SideToMove`).
- `GameState` (`Matches/GameState.cs`): immutable board snapshot (`Board`, `Pieces`, `SideToMove`, `MovesCount`, `LastMove`). Never mutate pieces or dictionaries stored in a `GameState`.
- `Board` (`Board/Board.cs`): supports arbitrary width/height, holes, and per-side promotion squares (default: farthest existing square per column in the side's forward direction).
- `Move` (`Matches/Move.cs`): `From`, `To`, `Mode` (v1 legacy), `Kind` (`[Flags] MoveKind`), `Promotion` (`PieceType?`).
- `BoardChange` (`Matches/BoardChange.cs`): ordered atomic visual deltas (`Moved`, `Captured`, `Promoted`) recorded during execution so UI layers do not interpret rules.
- `MatchOutcome` (`Matches/MatchOutcome.cs`): side-based outcome (`IsOver`, `Winner`, `Reason`). Domain never knows about Human vs CPU.

## Pieces (Composition)
- `Piece` (`Pieces/Piece.cs`) is a single immutable `sealed record` composed of `Id`, `Owner`, `Type`, `HasMoved`, `Patterns` (`IReadOnlyList<IMovePattern>`), and `Abilities` (`[Flags] PieceAbility`).
- Rules must inspect `piece.Has(PieceAbility.*)` rather than `piece.Type` so custom pieces and power-ups work automatically.
- `IMovePattern` separates `GetMoves(...)` (pseudo-legal moves) from `GetAttackedSquares(...)` (threatened squares for check detection). Built-in patterns: `SlidePattern`, `LeapPattern`, `ForwardPushPattern`, `ForwardDiagonalCapturePattern`.
- Use `IPieceFactory` (`StandardPieceFactory`) to instantiate standard pieces and promotions. Promoted pieces keep their original `Id`.

## Rule Services
`GameRulesFacade` (`Rules/GameRulesFacade.cs`, implementing `IGameRulesFacade`) is a facade over `RuleSet` composing small, mockable services:
- `IMoveGenerator` (`MoveGenerator`): combines piece `Patterns`, `ISpecialMoveRule` implementations, and `IPromotionRule.Expand`.
- `ISpecialMoveRule`: self-contained special rules that both generate moves and apply side effects on `MoveExecutionContext` (`CastlingRule`, `EnPassantRule`).
- `IPromotionRule` (`PromotionRule`): expands moves onto promotion squares into one move per allowed `PieceType` and builds the promoted piece.
- `IAttackDetector` (`AttackDetector`): detects attacked squares and check (`IsInCheck` checks every `PieceAbility.Royal` piece).
- `IMoveExecutor` (`MoveExecutor`): executes a move **without validation** (used both after validation and during AI search), updates `HasMoved`, sets `LastMove`, and records `BoardChange` entries via `MoveExecutionContext`.
- `ILegalMoveFilter` (`LegalMoveFilter`): filters out moves leaving any own `Royal` piece in check.
- `IOutcomeEvaluator` (`OutcomeEvaluator`) + `IDrawRule` (`StalemateRule`, `MoveLimitRule`): evaluates checkmate and extensible draw conditions.

## Legacy V1 Compatibility
`GameRules`, `GameOutcome`, `LegacyApi`, `Piece.GetPieceType()`, and `MoveMode` exist only for `CheckTheGreat.Godot` v1 compatibility. Remove them only after Godot migrates (see `docs/v2-migration.md`).
