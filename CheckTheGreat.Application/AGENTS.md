# CheckTheGreat.Application – Agent Instructions

## Responsibility
Orchestrates match use cases between the presentation layer (Godot) and `Domain`/`AI`. Keeps the turn lifecycle explicit and exposes pure DTOs at the boundary.

## V2 API (Preferred)
- `MatchFacade` (`Matches/MatchFacade.cs`): primary entry point backed by `Match`, `IGameRulesFacade`, `MatchSettings`, `IMoveSelector` (white/black), and `IMatchMapper`.
  - Keep human and CPU actions separate: `PlayHumanMove(MoveDto)` and `PlayCpuMoveAsync(SearchOptions, CancellationToken)`.
  - Keep the turn sequence explicit: verify turn/controller (`EnsureTurn`) → select move (`SelectCpuMoveAsync`, CPU only) → resolve/validate (`ResolveLegalMove` / `ValidateMove`) → execute & record (`ApplyAndEvaluate` → `Match.AddGameState`) → map to `TurnResultDto`.
  - Expose `GetStatus()` (`MatchStatusDto`: `Outcome`, `SideToMove`, `Controller`) as the single source of truth for whose turn it is, plus `GetState()`, `GetHistory()`, and `GetLegalMovesFrom(SquareDto)`.
- Pure DTOs (`Matches/Dtos/`): `SquareDto`, `BoardDto`, `PieceDto`, `MoveDto`, `BoardChangeDto`, `GameStateDto`, `MatchOutcomeDto`, `MatchStatusDto`, `TurnResultDto`.
  - `TurnResultDto` carries `StateAfter`, `Move`, `Kind` (`MoveKind` flags for SFX/VFX), ordered `Changes` (`BoardChangeDto` list for animations), `IsCheck`, and `Status`. The UI should never have to infer castling, en passant, or promotion logic.
- Mappers (`Matches/Mappers/`): `IMatchMapper` / `MatchMapper` translates between Domain models and Application DTOs.
- `InitialPositionFactory` (`Matches/InitialPositionFactory.cs`): creates the standard 8x8 starting `GameState` using `IPieceFactory`.

## Legacy V1 Adapter
- `MatchController` (`Matches/MatchController.cs`) is marked `[Obsolete(LegacyApi.Message)]` and delegates to `MatchFacade`.
- Do not break its public constructor or method signatures (including `whiteAi`/`blackAi` parameter names) while `CheckTheGreat.Godot` still depends on v1.
- In `GetCandidateMoves`, keep deduplicating promotion moves per destination square (defaulting to `Queen`) so Godot v1's dictionary lookup does not throw on duplicate keys.
- Remove `MatchController` once Godot completes `docs/v2-migration.md`.
