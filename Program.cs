using System;
using System.Diagnostics;
using System.Linq;

namespace PyramidSolver;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("Usage: PyramidSolver <cards-file>");
            return 1;
        }

        Game game;
        try
        {
            game = Game.LoadFromFile(args[0]);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Load error: {ex.Message}");
            return 2;
        }

        Console.WriteLine("Initial layout:");
        Printer.PrintState(Console.Out, game, GameState.Initial());
        Console.WriteLine();
        Console.WriteLine($"Stock (top first): {string.Join(" ", game.Stock.Select(c => c.ToString()))}");
        Console.WriteLine();

        var solver = new Solver(game);
        var sw = Stopwatch.StartNew();
        var solution = solver.Solve();
        sw.Stop();

        Console.WriteLine($"States visited: {solver.StatesVisited}");
        Console.WriteLine($"Time: {sw.Elapsed.TotalSeconds:0.000}s");
        Console.WriteLine();

        if (solution == null)
        {
            Console.WriteLine("No solution found.");
            return 3;
        }

        Console.WriteLine($"Solution: {solution.Count} moves");
        Console.WriteLine(new string('=', 60));
        PrintSolution(game, solution);
        return 0;
    }

    private static void PrintSolution(Game game, System.Collections.Generic.List<Move> solution)
    {
        var state = GameState.Initial();
        for (int i = 0; i < solution.Count; i++)
        {
            var move = solution[i];
            Console.WriteLine();
            Console.WriteLine($"Step {i + 1,3}. {move}");
            state.ApplyMove(move, game.Stock.Length);
            Printer.PrintState(Console.Out, game, state);
        }
        Console.WriteLine();
        Console.WriteLine(state.PyramidMask == 0
            ? "Pyramid cleared — solved!"
            : "WARNING: pyramid not empty after replay.");
    }
}
