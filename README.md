# PyramidSolver

A console solver for the Pyramid solitaire, written in C# / .NET 10.

## Rules

The game is played with a standard 52-card deck.

**Layout.** 28 cards are dealt into a pyramid: 1 card in the top row, 2 in the next, and so on up to 7 in the bottom row. The remaining 24 cards form the stock.

**Removals.** A card (or pair of cards) can be removed when its rank sums to 13:

| Combination |
|-------------|
| K (alone)   |
| Q + A       |
| J + 2       |
| 10 + 3      |
| 9 + 4       |
| 8 + 5       |
| 7 + 6       |

A pyramid card is available only when both cards covering it from below have already been removed.

**Stock.** The stock is dealt three cards at a time, right to left, onto three independent waste stacks:

- the 1st card of a deal goes to the **right** stack,
- the 2nd card to the **middle** stack,
- the 3rd card to the **left** stack.

Only the top card of each waste stack is available for play. Each new deal places one card on top of each stack. The stock may only be traversed once — no redeal.

**Goal.** Clear all 28 pyramid cards before the stock is exhausted. Cards left in the stock or the waste at the end do not matter.

## Prerequisites

- **To build from source:** .NET 10 SDK — [download from Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).
- **To run a prebuilt binary:** .NET 10 Runtime — [download from Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) (pick "Runtime" for your OS; the SDK already includes the runtime, so install only one).

Both are available for Windows, Linux and macOS on the same page.

## Build

```sh
dotnet build -c Release
```

## Usage

```sh
dotnet run -c Release -- <cards-file>
```

Example:

```sh
dotnet run -c Release -- cards.txt
```

## Release binaries

Prebuilt single-file, framework-dependent binaries can be produced for Windows and Linux. They require the .NET 10 Runtime (see *Prerequisites* above) and are roughly 100–200 KB each.

```sh
dotnet publish -c Release -r win-x64   --self-contained false -p:PublishSingleFile=true -o release/win-x64
dotnet publish -c Release -r linux-x64 --self-contained false -p:PublishSingleFile=true -o release/linux-x64
```

This produces:

- `release/win-x64/PyramidSolver.exe` — Windows x64
- `release/linux-x64/PyramidSolver` — Linux x64

Usage of the binaries mirrors `dotnet run`:

```sh
# Windows
release\win-x64\PyramidSolver.exe cards.txt

# Linux
./release/linux-x64/PyramidSolver cards.txt
```

## Input file format

The loader reads the file as whitespace-separated tokens and picks out anything that looks like a card; all other tokens (row numbers, blank lines, etc.) are ignored. The first 28 card tokens form the pyramid, read row by row from top to bottom and left to right. The remaining 24 tokens are the stock, from the top of the deck downward.

Card tokens are two characters — a rank followed by a suit:

- Ranks: `A 2 3 4 5 6 7 8 9 T J Q K`
- Suits: `s` (spades), `c` (clubs), `d` (diamonds), `h` (hearts)

### Example

```
1   6c
2   3d 7s
3   Kc 9c Td
4   9h 3h Ah 3c
5   4s Js 9s 2c 5h
6   8c Qs 8h Ks 4h 9d
7   Ad 6s Th 2h 5c Ac 4d

    Tc 7d 5s Jh Jd 4c Jc Qc 6d 6h 7h 5d 2s Qh Qd Kh As Kd 8s 2d 3s 7c Ts 8d
```

### Validation

On load the file is validated:

- exactly 52 cards must be present,
- each of the 52 distinct cards must appear exactly once.

Any duplicate, missing card, or unknown token triggers an error with a clear message.

## Output

The program prints:

1. the initial pyramid and waste layout,
2. the stock in deal order,
3. solver statistics (states visited, elapsed time),
4. if solvable — the full solution as a numbered list of steps. After each step the pyramid and waste are reprinted, with `--` marking removed pyramid positions, the top card of each waste stack, and the number of cards remaining in the stock.

If no solution exists in a single pass, the program reports it and exits with a non-zero code.

## Algorithm

The current solver is a straightforward brute-force depth-first search with memoisation:

- **State** is encoded as three values packed into a single `long`:
  - a 28-bit pyramid bitmask (which pyramid cards are still present),
  - the stock position (how many cards have been dealt),
  - a 24-bit waste bitmask (which dealt cards are still in their waste stack).
- **Moves** generated at every state are: remove an available King, remove any pair of available cards that sums to 13, or deal the next three cards from the stock.
- **Memoisation** is a `HashSet<long>` of visited state keys; the search never revisits a state.

The 3-stack waste is fully reconstructible from `(stockPos, wasteMask)` because stock card `i` always belongs to stack `i % 3` (0 = right, 1 = middle, 2 = left), so only its presence needs to be tracked.

## Project layout

| File | Purpose |
|------|---------|
| `Card.cs`       | Card value type, parsing, formatting. |
| `Game.cs`       | Deck loading and validation; pyramid child-index table. |
| `GameState.cs`  | Mutable state struct with `ApplyMove`, accessibility and waste-top helpers. |
| `Move.cs`       | Move record (Deal / RemoveKing / RemovePair) and formatting. |
| `Solver.cs`     | DFS search with memoisation. |
| `Printer.cs`    | Human-readable rendering of pyramid and waste. |
| `Program.cs`    | Entry point: load, solve, replay solution step by step. |
