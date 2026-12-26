# Migrazione da API v1 a API v2 (Godot + pulizia backend)

La v1 (`MatchController`) è stata mantenuta come adattatore per non rompere `CheckTheGreat.Godot`, ma non supporta correttamente le animazioni di arrocco, en passant e la scelta del pezzo in promozione (nella v1 promuove sempre a Donna).

Questa guida spiega passo per passo come migrare Godot alla v2 (`MatchService`) e cosa rimuovere poi dal backend.

---

## Parte 1: Modifiche in `CheckTheGreat.Godot`

### 1. Creazione della partita (`GameManager.cs`)

Sostituisci `MatchController` con `MatchService`:

```csharp
var initialState = InitialPositionFactory.CreateStandard();
var rules = new GameRules();
var settings = new MatchSettings(
    WhiteController: ControllerType.Human,
    BlackController: ControllerType.Cpu);

Match = new MatchService(
    initialState,
    rules,
    settings,
    whiteAi: new MinimaxAi(rules, new Evaluator()),
    blackAi: new MinimaxAi(rules, new Evaluator()));
```

### 2. Lettura tipo pezzo (`Level.cs`)

Sostituisci `kvp.Value.GetPieceType()` con `kvp.Value.Type`.

### 3. Mosse legali del pezzo selezionato (`TurnManager.cs`)

Sostituisci `GetCandidateMoves(...)` con `GetLegalMovesFrom(Square)`:

```csharp
var from = new Square(_selectedPieceStartingPosition.Col - 1, _selectedPieceStartingPosition.Row - 1);
var legalMoves = _gameManager.Match.GetLegalMovesFrom(from);
```

**Attenzione alla promozione:** quando un pedone raggiunge una casella di promozione, `legalMoves` contiene **più mosse con lo stesso `To`**, una per ogni `Move.Promotion` (`Queen`, `Rook`, `Bishop`, `Knight`).

- Non usare `Dictionary<CellPosition, Move>` con `Add(cell, move)` (andrebbe in errore per chiave duplicata).
- Raggruppa per casella di destinazione (`Dictionary<CellPosition, List<Move>>`): se la lista ha 1 elemento gioca subito la mossa; se ha più elementi mostra la UI di scelta promozione e passa a `PlayHumanMove` la `Move` corrispondente al `PieceType` scelto.

### 4. Giocare i turni e leggere lo stato (`TurnManager.cs` / `GameManager.cs`)

- Turno umano: `TurnResult result = _gameManager.Match.PlayHumanMove(move);` (non serve più passare `Side`).
- Turno CPU: `TurnResult result = await _gameManager.Match.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 3));`
- Per sapere a chi tocca (invece di tenere un `Turn` locale separato):

```csharp
var status = _gameManager.Match.GetStatus();
if (status.Outcome.IsOver)
{
    // partita finita: usa status.Outcome.Winner (Side?) e status.Outcome.Reason (Checkmate, Stalemate, MoveLimit)
}
else if (status.Controller == ControllerType.Cpu)
{
    PlayCpuTurn();
}
```

### 5. Animare il risultato (`GameManager.cs` + `PieceManager.cs`)

`TurnResult` fornisce tutto già pronto, senza dover interpretare le regole in Godot:

1. **`result.Kind` (`MoveKind`, enum `[Flags]`)** per effetti/suoni:
   - `result.Kind.HasFlag(MoveKind.Castling)` -> suono arrocco
   - `result.Kind.HasFlag(MoveKind.EnPassant)` -> effetto en passant
   - `result.Kind.HasFlag(MoveKind.Promotion)` -> effetto promozione
   - `result.Kind.HasFlag(MoveKind.Capture)` -> suono cattura
   - `result.IsCheck` -> avviso scacco
2. **`result.Changes` (`IReadOnlyList<BoardChange>`)** in ordine esatto per aggiornare la scacchiera:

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

3. **`result.Status`** per decidere subito se terminare la partita o passare al turno successivo.

### 6. Pannello di fine partita (`EndGamePanel.cs`)

Sostituisci `GameOutcome` con `MatchOutcome` (e opzionalmente `MatchSettings` se vuoi sapere se il vincitore era umano o CPU):

- `outcome.IsOver == false` -> partita in corso
- `outcome.IsDraw` -> pareggio (motivo in `outcome.Reason`: `Stalemate`, `MoveLimit`)
- `outcome.Winner` -> `Side.White` o `Side.Black` (motivo in `outcome.Reason`: `Checkmate`)

---

## Parte 2: Pulizia del backend dopo la migrazione

Una volta che Godot non usa più nulla della v1 (nessun warning `CS0618`), rimuovi dal backend:

1. `CheckTheGreat.Application/Matches/MatchController.cs` (intero file `[Obsolete]`).
2. `CheckTheGreat.Domain/Matches/GameOutcome.cs` (intero file `[Obsolete]`).
3. `CheckTheGreat.Domain/LegacyApi.cs` (intero file).
4. Il metodo `Piece.GetPieceType()` in `CheckTheGreat.Domain/Pieces/Piece.cs`.
5. L'enum `MoveMode` e il parametro `Mode` dal record `Move` in `CheckTheGreat.Domain/Matches/Move.cs` (e i relativi riferimenti nei pattern e nelle regole).
