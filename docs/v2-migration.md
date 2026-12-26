# Migrazione da API v1 a API v2 (Godot + pulizia backend)

La v1 (`MatchController` e `GameRules`) è stata mantenuta come adattatore per non rompere `CheckTheGreat.Godot`, ma non supporta correttamente le animazioni di arrocco, en passant e la scelta del pezzo in promozione (nella v1 promuove sempre a Donna).

La v2 espone **DTO puri** (`CheckTheGreat.Application.Matches.Dtos`) attraverso `MatchFacade`, così Godot non deve interpretare le regole né dipendere dai modelli interni del Domain.

---

## Parte 1: Modifiche in `CheckTheGreat.Godot`

### 1. Creazione della partita (`GameManager.cs`)

Sostituisci `MatchController` e `GameRules` con `MatchFacade` e `GameRulesFacade`:

```csharp
var initialState = InitialPositionFactory.CreateStandard();
var rules = new GameRulesFacade();
var settings = new MatchSettings(
    WhiteController: ControllerType.Human,
    BlackController: ControllerType.Cpu);

Match = new MatchFacade(
    initialState,
    rules,
    settings,
    whiteAi: new MinimaxAi(rules, new Evaluator()),
    blackAi: new MinimaxAi(rules, new Evaluator()));
```

### 2. Lettura dello stato iniziale (`Level.cs`)

`Match.GetState()` restituisce un `GameStateDto` (con `BoardDto` e `IReadOnlyDictionary<SquareDto, PieceDto> Pieces`).
Al posto di `kvp.Value.GetPieceType()` leggi direttamente `kvp.Value.Type`.

### 3. Mosse legali del pezzo selezionato (`TurnManager.cs`)

Sostituisci `GetCandidateMoves(...)` con `GetLegalMovesFrom(SquareDto)`:

```csharp
var from = new SquareDto(_selectedPieceStartingPosition.Col - 1, _selectedPieceStartingPosition.Row - 1);
var legalMoves = _gameManager.Match.GetLegalMovesFrom(from); // IReadOnlyList<MoveDto>
```

**Attenzione alla promozione:** quando un pedone raggiunge una casella di promozione, `legalMoves` contiene **più `MoveDto` con lo stesso `To`**, uno per ogni `MoveDto.Promotion` (`Queen`, `Rook`, `Bishop`, `Knight`).

- Non usare `Dictionary<CellPosition, MoveDto>` con `Add(cell, move)` (andrebbe in errore per chiave duplicata).
- Raggruppa per casella di destinazione (`Dictionary<CellPosition, List<MoveDto>>`): se la lista ha 1 elemento gioca subito la mossa; se ha più elementi mostra la UI di scelta promozione e passa a `PlayHumanMove` il `MoveDto` corrispondente al `PieceType` scelto.

### 4. Giocare i turni e leggere lo stato (`TurnManager.cs` / `GameManager.cs`)

- Turno umano: `TurnResultDto result = _gameManager.Match.PlayHumanMove(moveDto);` (non serve più passare `Side`).
- Turno CPU: `TurnResultDto result = await _gameManager.Match.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 3));`
- Per sapere a chi tocca (invece di tenere un `Turn` locale separato):

```csharp
var status = _gameManager.Match.GetStatus(); // MatchStatusDto
if (status.Outcome.IsOver)
{
    // partita finita: usa status.Outcome.Winner (Side?), status.Outcome.IsDraw e status.Outcome.Reason
}
else if (status.Controller == ControllerType.Cpu)
{
    PlayCpuTurn();
}
```

### 5. Animare il risultato (`GameManager.cs` + `PieceManager.cs`)

`TurnResultDto` fornisce tutto già pronto, senza dover interpretare le regole in Godot:

1. **`result.Kind` (`MoveKind`, enum `[Flags]`)** per effetti/suoni:
   - `result.Kind.HasFlag(MoveKind.Castling)` -> suono arrocco
   - `result.Kind.HasFlag(MoveKind.EnPassant)` -> effetto en passant
   - `result.Kind.HasFlag(MoveKind.Promotion)` -> effetto promozione
   - `result.Kind.HasFlag(MoveKind.Capture)` -> suono cattura
   - `result.IsCheck` -> avviso scacco
2. **`result.Changes` (`IReadOnlyList<BoardChangeDto>`)** in ordine esatto per aggiornare la scacchiera:

```csharp
foreach (var change in result.Changes)
{
    var from = new CellPosition(change.From.X + 1, change.From.Y + 1);
    var to = new CellPosition(change.To.X + 1, change.To.Y + 1);

    switch (change.Kind)
    {
        case BoardChangeKind.Captured:
            _pieceManager.RemovePieceAt(from); // rimuove il pezzo catturato (funziona anche per en passant)
            break;
        case BoardChangeKind.Moved:
            _pieceManager.AnimateMove(from, to); // sposta il pezzo (nell'arrocco arriva sia per Re che per Torre)
            break;
        case BoardChangeKind.Promoted:
            _pieceManager.ChangePieceType(to, change.NewType!.Value); // aggiorna sprite del pezzo promosso
            break;
    }
}
```

3. **`result.Status`** (`MatchStatusDto`) per decidere subito se terminare la partita o passare al turno successivo.

### 6. Pannello di fine partita (`EndGamePanel.cs`)

Sostituisci `GameOutcome` con `MatchOutcomeDto` (e opzionalmente `MatchSettings` se vuoi sapere se il vincitore era umano o CPU):

- `outcome.IsOver == false` -> partita in corso
- `outcome.IsDraw` -> pareggio (motivo in `outcome.Reason`: `Stalemate`, `MoveLimit`)
- `outcome.Winner` -> `Side.White` o `Side.Black` (motivo in `outcome.Reason`: `Checkmate`)

---

## Parte 2: Pulizia del backend dopo la migrazione

Una volta che Godot non usa più nulla della v1 (nessun warning `CS0618`), rimuovi dal backend:

1. `CheckTheGreat.Application/Matches/MatchController.cs` (intero file `[Obsolete]`).
2. `CheckTheGreat.Domain/Rules/GameRules.cs` (intero file `[Obsolete]`).
3. `CheckTheGreat.Domain/Matches/GameOutcome.cs` (intero file `[Obsolete]`).
4. `CheckTheGreat.Domain/LegacyApi.cs` (intero file).
5. Il metodo `Piece.GetPieceType()` in `CheckTheGreat.Domain/Pieces/Piece.cs`.
6. L'enum `MoveMode` e il parametro `Mode` dal record `Move` in `CheckTheGreat.Domain/Matches/Move.cs` (e i relativi riferimenti nei pattern e nelle regole).
7. *(Opzionale)* Rinomina il namespace `CheckTheGreat.Domain.Board` in `CheckTheGreat.Domain.Boards` (eliminando la collisione `Board.Board`) e `MinimaxAi` in `NegamaxMoveSelector`.
