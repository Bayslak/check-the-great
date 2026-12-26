# CheckTheGreat – Agent Instructions

## Communication & Style
- Always communicate with the user in **Italian**.
- Write all code, identifiers, comments, XML docs, and exception messages in **English**.
- Use **as few comments as possible**. Add XML `<summary>` tags only when genuinely helpful on class methods, properties, or fields.
- Do not create summary `.md` files unless explicitly requested.
- Before making large or structural changes, ask clarifying questions and share design thoughts rather than immediately rewriting code.

## Scope & Project Boundaries
- Backend projects: `CheckTheGreat.Domain`, `CheckTheGreat.AI`, `CheckTheGreat.Application`, `CheckTheGreat.Testing`, `CheckTheGreat.Domain.Test`, `CheckTheGreat.Application.Test`.
- **Do not modify `CheckTheGreat.Godot`** unless explicitly instructed.
- Maintain compilation compatibility with `CheckTheGreat.Godot` until the v2 migration is completed (see `docs/v2-migration.md`). Legacy v1 symbols are marked with `[Obsolete(LegacyApi.Message)]`.

## Architecture & Design Principles
- Follow **Domain-Driven Design (DDD)**: domain invariants live in the Domain layer; Application orchestrates use cases; AI only depends on Domain.
- Design for **atomic unit testing** with **xUnit** and **Moq**: keep services small behind focused interfaces, prefer immutable state/records, and place shared test builders (such as `GameStateBuilder`) in `CheckTheGreat.Testing`.
- This is a **chess variant**, not strictly standard chess: boards can have arbitrary dimensions, holes, and custom promotion squares; future features include custom pieces, power-ups, and scenarios with multiple royal pieces. Avoid hardcoding 8x8 assumptions or checking `PieceType` in rules.

## Naming Conventions
- Domain objects: plain names without suffix (`Match`, `GameState`, `Move`, `Piece`).
- Facades: `*Facade` (`GameRulesFacade`, `MatchFacade`).
- DTOs (Application boundary): `*Dto` (`TurnResultDto`, `MatchStatusDto`, `GameStateDto`, `MoveDto`, `BoardChangeDto`, `MatchOutcomeDto`, `SquareDto`, `BoardDto`, `PieceDto`).
- Mappers: `*Mapper` (`MatchMapper` / `IMatchMapper`).

## Project-Specific Guides
- `CheckTheGreat.Domain/AGENTS.md`
- `CheckTheGreat.AI/AGENTS.md`
- `CheckTheGreat.Application/AGENTS.md`
- `docs/pieces-and-abilities.md` & `docs/v2-migration.md` (written in Italian for the Godot developer)
