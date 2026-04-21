using System.IO;
using System.Linq;

namespace PyramidSolver;

public static class Printer
{
    private const string EmptySlot = "--";

    public static void PrintPyramid(TextWriter w, Game game, GameState state)
    {
        int idx = 0;
        for (int row = 0; row < 7; row++)
        {
            w.Write(new string(' ', (6 - row) * 2));
            for (int col = 0; col <= row; col++)
            {
                string cell = state.IsPyramidCardPresent(idx)
                    ? game.Pyramid[idx].ToString()
                    : EmptySlot;
                w.Write(cell);
                w.Write("  ");
                idx++;
            }
            w.WriteLine();
        }
    }

    public static void PrintState(TextWriter w, Game game, GameState state)
    {
        PrintPyramid(w, game, state);
        w.Write("Waste:");
        for (int stk = 0; stk < 3; stk++)
        {
            string name = stk switch { 0 => "right", 1 => "middle", 2 => "left", _ => "?" };
            int top = state.WasteTop(stk);
            int depth = CountWaste(state, stk);
            string top_s = top >= 0 ? $"{game.Stock[top]}(x{depth})" : "--";
            w.Write($"  {name}={top_s}");
        }
        int remaining = game.Stock.Length - state.StockPos;
        w.WriteLine($"   Stock: {remaining} left");
    }

    private static int CountWaste(GameState state, int stk)
    {
        int n = 0;
        for (int i = 0; i < state.StockPos; i++)
        {
            if ((i % 3) == stk && (state.WasteMask & (1u << i)) != 0) n++;
        }
        return n;
    }
}
