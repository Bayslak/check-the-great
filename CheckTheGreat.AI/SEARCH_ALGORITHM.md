# Algoritmo di ricerca (`MinimaxAi`)

`MinimaxAi` (`CheckTheGreat.AI/Search/MinimaxAi.cs`) sceglie la mossa della CPU combinando **Negamax**, **Alpha-Beta Pruning**, **Iterative Deepening** e **Move Ordering**.

## Legenda acronimi e termini

| Termine | Significato |
|---|---|
| **PV** (`pvMove`) | *Principal Variation*: la mossa migliore trovata alla profondità precedente. |
| **MVV-LVA** | *Most Valuable Victim – Least Valuable Attacker*: ordina le catture provando prima quelle in cui un pezzo poco prezioso cattura uno molto prezioso. |
| **Ply** | Una singola semimossa (un turno del Bianco **oppure** un turno del Nero). |
| **Alpha ($\alpha$)** | Punteggio minimo che il giocatore di turno è già certo di ottenere. |
| **Beta ($\beta$)** | Punteggio massimo che l'avversario gli lascerà ottenere (soglia di taglio). |

---

## Flusso dell'algoritmo

```mermaid
flowchart TD
    Start["ChooseMove(state, options)"] --> CheckEnd{"Partita già finita?"}
    CheckEnd -- "Sì" --> RetTerm["Ritorna SearchResult(null, TerminalScore)"]
    CheckEnd -- "No" --> InitOrder["OrderMoves(moves): promozioni e catture MVV-LVA prima"]
    InitOrder --> IDLoop["Iterative Deepening: depth = 1 .. MaxDepth"]

    IDLoop --> PromotePV["PromotePvMove: sposta in testa la miglior mossa di depth - 1"]
    PromotePV --> Root["Root(state, orderedRootMoves, depth)"]
    Root --> Budget{"NodeBudgetExceededException?"}
    Budget -- "Sì" --> RetBest["Ritorna best dell'ultima profondità completata"]
    Budget -- "No" --> SaveBest["Aggiorna best = (move, score, depth)"]
    SaveBest --> MoreDepth{"depth < MaxDepth?"}
    MoreDepth -- "Sì" --> IDLoop
    MoreDepth -- "No" --> RetBest

    subgraph SearchSub["Search(state, depth, alpha, beta, ply) — Negamax + Alpha-Beta"]
        direction TB
        S0["Controlla CancellationToken e Nodes < MaxNodes"] --> SLeaf{"depth == 0?"}
        SLeaf -- "Sì" --> Eval["EvaluateLeaf(state) tramite IEvaluator"]
        SLeaf -- "No" --> Gen["rules.GetLegalMoves(state) + GetOutcome"]
        Gen --> STerm{"outcome.IsOver?"}
        STerm -- "Sì" --> TermScore["TerminalScore: ±(MateScore - ply) o 0"]
        STerm -- "No" --> SOrder["OrderMoves(moves): catture MVV-LVA e promozioni"]
        SOrder --> MoveLoop["Per ogni mossa: score = -Search(after, depth-1, -beta, -alpha, ply+1)"]
        MoveLoop --> UpdateAB["best = max(best, score); alpha = max(alpha, score)"]
        UpdateAB --> Cutoff{"alpha >= beta?"}
        Cutoff -- "Sì (Taglio Alpha-Beta)" --> RetScore["Ritorna best"]
        Cutoff -- "No" --> NextMove{"Altre mosse?"}
        NextMove -- "Sì" --> MoveLoop
        NextMove -- "No" --> RetScore
    end

    Root -. "per ogni mossa radice" .-> S0
```

---

## Componenti chiave

### 1. Negamax
Invece di scrivere due rami separati per Bianco (minimizza) e Nero (massimizza), `IEvaluator.Evaluate(state)` restituisce sempre un punteggio **dal punto di vista del lato che deve muovere (`SideToMove`)**.
Di conseguenza il punteggio di una mossa è semplicemente il negato del miglior punteggio dell'avversario:
```csharp
var score = -Search(stateAfter, depth - 1, -beta, -alpha, ply + 1);
```
Questo funziona automaticamente sia quando la CPU gioca col Nero sia quando gioca col Bianco.

### 2. Alpha-Beta Pruning
Durante la ricerca si mantengono due limiti:
- **`alpha`**: il punteggio minimo che il giocatore di turno è già sicuro di ottenere.
- **`beta`**: il punteggio massimo che l'avversario gli concederà (ha già un'alternativa migliore altrove).

Appena `alpha >= beta`, il ramo corrente non può più migliorare il risultato finale e viene interrotto subito (`break`). Il risultato resta **matematicamente identico** a un minimax completo.

### 3. Iterative Deepening e `pvMove`
La ricerca non parte direttamente da `MaxDepth`, ma esegue `depth = 1, 2, ..., MaxDepth`:
- Alla fine di ogni profondità salva la mossa migliore (`pvMove`, *Principal Variation*).
- Alla profondità successiva `PromotePvMove` sposta `pvMove` al primo posto della lista radice, così da alzare subito `alpha` e massimizzare i tagli alpha-beta.
- Se si esaurisce il budget di nodi (`MaxNodes`), l'algoritmo interrompe la profondità corrente e restituisce il miglior risultato dell'ultima profondità completata.

### 4. Move Ordering (MVV-LVA)
Prima di esplorare i rami, `OrderMoves` assegna una priorità alle mosse:
1. **`pvMove`** (solo al nodo radice, priorità massima).
2. **Catture** ordinate per **MVV-LVA** (*Most Valuable Victim – Least Valuable Attacker*): `10_000 + 10 * victimValue - attackerValue` (es. Pedone × Donna viene provata prima di Donna × Pedone).
3. **Promozioni**: `9_000 + promotedPieceValue`.
4. **Mosse tranquille**: priorità `0`.

### 5. Valutazione delle foglie e degli esiti terminali
- Sui **nodi foglia (`depth == 0`)** si chiama direttamente `Evaluator.Evaluate(state)` (materiale + bonus posizionale + mobilità) senza generare le mosse legali.
- Sui **nodi terminali** (`Checkmate` / `Draw`) si restituisce `0` per la patta e `±(MateScore - ply)` per lo scacco matto, così la CPU preferisce sempre il **matto più rapido** (e ritarda il più possibile una sconfitta inevitabile).
