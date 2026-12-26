# CheckTheGreat.Application – Agent Instructions

## Responsibility
Orchestrates match use cases between the presentation layer (Godot) and `Domain`/`AI`. Keeps the turn lifecycle explicit and easy to follow.

## V2 API (Preferred)
- `MatchService` (`Matches/MatchService.cs`): primary entry point backed by `Match`, `IGameRules`, `MatchSettings`, and `IMoveSelector` (white/black).
  - Keep human and CPU actions separate: `PlayHumanMove(Move)` and `PlayCpuMoveAsync(SearchOptions, CancellationToken)`.
  - Keep the turn sequence explicit: verify turn/controller (`EnsureTurn`) → select move (`SelectCpuMoveAsync`, CPU only) → validate (`ValidateMove`) → execute & record (`ApplyAndEvaluate` → `Match.AddGameState`) → compute status & check → return `TurnResult`.
  - Expose `GetStatus()` (`MatchStatus`: `Outcome`, `SideToMove`, `Controller`) as the single source of truth for whose turn it is, plus `GetState()`, `GetHistory()`, and `GetLegalMovesFrom(Square)`.
- `TurnResult` (`Matches/TurnResult.cs`): carries `StateAfter`, `Move`, `Kind` (`MoveKind` flags for SFX/VFX), ordered `Changes` (`BoardChange` list for animations), `IsCheck`, and `Status`. The UI should never have to infer castling, en passant, or promotion logic.
- `InitialPositionFactory` (`Matches/InitialPositionFactory.cs`): creates the standard 8x8 starting `GameState` using `IPieceFactory`.

## Legacy V1 Adapter
- `MatchController` (`Matches/MatchController.cs`) is marked `[Obsolete(LegacyApi.Message)]` and delegates to `MatchService`.
- Do not break its public constructor or method signatures (including `whiteAi`/`blackAi` parameter names) while `CheckTheGreat.Godot` still depends on v1.
- In `GetCandidateMoves`, keep deduplicating promotion moves per destination square (defaulting to `Queen`) so Godot v1's dictionary lookup does not throw on duplicate keys.
- Remove `MatchController` once Godot completes `docs/v2-migration.md`.
