using System;

namespace PyramidSolver;

public struct GameState
{
    public uint PyramidMask;
    public int StockPos;
    public uint WasteMask;

    public static GameState Initial() => new() { PyramidMask = (1u << Game.PyramidSize) - 1 };

    public long Key() =>
        (long)PyramidMask
        | ((long)StockPos << 28)
        | ((long)WasteMask << 34);

    public bool IsPyramidCardPresent(int idx) => (PyramidMask & (1u << idx)) != 0;

    public bool IsPyramidAccessible(int idx)
    {
        if (!IsPyramidCardPresent(idx)) return false;
        if (Game.LeftChild[idx] == -1) return true;
        uint childMask = (1u << Game.LeftChild[idx]) | (1u << Game.RightChild[idx]);
        return (PyramidMask & childMask) == 0;
    }

    // Stack mapping: stock index i → stack (i % 3). 0=right, 1=middle, 2=left.
    public int WasteTop(int stk)
    {
        for (int i = StockPos - 1; i >= 0; i--)
        {
            if ((i % 3) == stk && (WasteMask & (1u << i)) != 0) return i;
        }
        return -1;
    }

    public void ApplyMove(Move m, int stockLength)
    {
        switch (m.Kind)
        {
            case MoveKind.RemoveKing:
                RemoveAt(m.Loc1);
                break;
            case MoveKind.RemovePair:
                RemoveAt(m.Loc1);
                RemoveAt(m.Loc2);
                break;
            case MoveKind.Deal:
                int avail = Math.Min(3, stockLength - StockPos);
                for (int i = 0; i < avail; i++)
                    WasteMask |= 1u << (StockPos + i);
                StockPos += avail;
                break;
        }
    }

    private void RemoveAt(int loc)
    {
        if (loc < Game.PyramidSize)
        {
            PyramidMask &= ~(1u << loc);
        }
        else
        {
            int stk = loc - 100;
            int top = WasteTop(stk);
            if (top < 0) throw new InvalidOperationException($"Waste stack {stk} is empty");
            WasteMask &= ~(1u << top);
        }
    }
}
