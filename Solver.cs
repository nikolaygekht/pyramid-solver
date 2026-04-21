using System;
using System.Collections.Generic;

namespace PyramidSolver;

public class Solver
{
    private readonly Game _game;
    private readonly HashSet<long> _visited = new();
    private readonly List<Move> _path = new();

    public long StatesVisited { get; private set; }

    public Solver(Game game)
    {
        _game = game;
    }

    public List<Move>? Solve()
    {
        _visited.Clear();
        _path.Clear();
        StatesVisited = 0;

        var state = GameState.Initial();
        if (Dfs(state)) return new List<Move>(_path);
        return null;
    }

    private bool Dfs(GameState state)
    {
        if (state.PyramidMask == 0) return true;

        if (!_visited.Add(state.Key())) return false;
        StatesVisited++;

        var moves = GenerateMoves(state);
        foreach (var m in moves)
        {
            var next = state;
            next.ApplyMove(m, _game.Stock.Length);

            _path.Add(m);
            if (Dfs(next)) return true;
            _path.RemoveAt(_path.Count - 1);
        }
        return false;
    }

    private List<Move> GenerateMoves(GameState state)
    {
        var moves = new List<Move>();
        var accessible = new List<(Card card, int loc)>(10);

        for (int i = 0; i < Game.PyramidSize; i++)
        {
            if (state.IsPyramidAccessible(i))
                accessible.Add((_game.Pyramid[i], i));
        }
        for (int stk = 0; stk < 3; stk++)
        {
            int top = state.WasteTop(stk);
            if (top >= 0)
                accessible.Add((_game.Stock[top], 100 + stk));
        }

        foreach (var (c, loc) in accessible)
        {
            if (c.Rank == 13)
                moves.Add(Move.King(loc, c));
        }

        for (int i = 0; i < accessible.Count; i++)
        {
            for (int j = i + 1; j < accessible.Count; j++)
            {
                if (accessible[i].card.Rank + accessible[j].card.Rank == 13)
                {
                    moves.Add(Move.Pair(
                        accessible[i].loc, accessible[i].card,
                        accessible[j].loc, accessible[j].card));
                }
            }
        }

        if (state.StockPos < _game.Stock.Length)
            moves.Add(Move.Deal());

        return moves;
    }
}
