# Guida ai pezzi, abilità e inizializzazione

Questa guida spiega come funzionano i pezzi nel backend, come crearli e come aggiungere power-up o scenari personalizzati.

---

## 1. Come è fatto un `Piece`

Non esistono più classi separate (`Pawn`, `Rook`, `King`, …). Esiste un unico record immutabile `Piece` definito per **composizione**:

- `Id`: identificativo univoco del pezzo nella partita (resta uguale anche dopo la promozione, così Godot sa quale sprite aggiornare).
- `Owner`: `Side.White` oppure `Side.Black`.
- `Type`: `PieceType` (`Pawn`, `Knight`, `Bishop`, `Rook`, `Queen`, `King`). Usato per grafica e valutazione AI, **non** per decidere le regole.
- `Patterns`: elenco di `IMovePattern` che descrivono come il pezzo si muove e quali caselle attacca.
- `Abilities`: un enum `[Flags]` (`PieceAbility`) con le abilità speciali del pezzo.
- `HasMoved`: `true` dopo che il pezzo ha effettuato almeno una mossa (usato per doppio passo e arrocco).

---

## 2. Come funzionano i `[Flags]` (`PieceAbility`)

`PieceAbility` usa un bit diverso per ogni abilità, così un singolo pezzo può avere più abilità insieme:

| Abilità | Significato |
|---|---|
| `None` | Nessuna abilità speciale |
| `Royal` | Non può restare sotto scacco; se è sotto scacco senza mosse legali è scacco matto |
| `CanCastle` | Può iniziare un arrocco (es. Re) |
| `CastlingPartner` | Può partecipare all'arrocco come partner (es. Torre) |
| `DoubleStep` | Può fare il doppio passo alla prima mossa (`!HasMoved`) |
| `CanPromote` | Promuove quando raggiunge una casella di promozione del proprio lato |
| `EnPassantCapturer` | Può catturare en passant |
| `EnPassantTarget` | Può essere catturato en passant subito dopo un suo `DoubleStep` |

### Operazioni utili

```csharp
// Combinare più abilità con OR (|)
var abilities = PieceAbility.Royal | PieceAbility.CanCastle;

// Controllare se un pezzo ha un'abilità
if (piece.Has(PieceAbility.CanCastle)) { ... }

// Aggiungere un'abilità (power-up) creando una copia immutabile
var boosted = piece with { Abilities = piece.Abilities | PieceAbility.DoubleStep };

// Rimuovere un'abilità
var nerfed = piece with { Abilities = piece.Abilities & ~PieceAbility.CanCastle };
```

---

## 3. Schemi di movimento (`IMovePattern`)

Ogni schema implementa `IMovePattern` con due metodi: mosse pseudo-legali e caselle attaccate (separate perché, ad esempio, il pedone avanza dritto ma attacca in diagonale).

Pattern disponibili in `CheckTheGreat.Domain.Pieces.Movement`:

- `SlidePattern(directions, maxRange)`: scorrimento in linea retta finché non incontra un pezzo, un buco o il bordo. Con `maxRange: 1` fa un solo passo (come il Re).
- `LeapPattern(offsets)`: salti a coordinate fisse, scavalca i pezzi (come il Cavallo).
- `ForwardPushPattern`: passo in avanti su casella vuota; aggiunge il doppio passo se il pezzo ha `DoubleStep` e `!HasMoved` e la casella intermedia è libera.
- `ForwardDiagonalCapturePattern`: cattura in diagonale in avanti.

### Esempio di power-up con pattern

```csharp
// Un Cavallo che può anche muoversi di 1 casella in ortogonale
var boostedKnight = knight with
{
    Patterns = [.. knight.Patterns, new SlidePattern(StandardPieceFactory.Orthogonal, maxRange: 1)]
};
```

---

## 4. Come inizializzare i pezzi e la partita

### Partita standard 8x8

```csharp
var initialState = InitialPositionFactory.CreateStandard();
```

### Scacchiera e pezzi personalizzati

Usa `StandardPieceFactory` (o una tua implementazione di `IPieceFactory`) per creare i pezzi e costruisci `Board` e `GameState`:

```csharp
var factory = new StandardPieceFactory();

// Scacchiera 6x6 con due buchi (caselle mancanti)
var holes = new[] { new Square(2, 2), new Square(3, 3) };
var board = new Board(width: 6, height: 6, holes: holes);

var pieces = new Dictionary<Square, Piece>
{
    [new Square(0, 0)] = factory.Create(PieceType.King, id: 1, Side.White),
    [new Square(5, 5)] = factory.Create(PieceType.King, id: 2, Side.Black),
    [new Square(1, 1)] = factory.Create(PieceType.Pawn, id: 3, Side.White)
};

var initialState = new GameState(board, pieces, Side.White);
```

Note utili:
- Le coordinate `(0, 0)` sono in basso a sinistra. `Side.White` avanza verso `Y` crescente (`+1`), `Side.Black` verso `Y` decrescente (`-1`).
- Di default le caselle di promozione sono l'ultima casella esistente in ogni colonna nella direzione di marcia (i buchi vengono già gestiti). Si possono sovrascrivere passando `promotionSquares` al costruttore di `Board`.
- Gli `Id` dei pezzi devono essere univoci nello stato.
- Un `GameState` è **immutabile**: non modificare mai i pezzi o lo stato a mano; lascia che siano `MatchFacade` / `IGameRulesFacade` a produrre il nuovo stato.
