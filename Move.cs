using System;

namespace PyramidSolver;

public enum MoveKind : byte
{
    Deal,
    RemoveKing,
    RemovePair,
}

// Location codes:
//   0..27   — pyramid index
//   100..102 — waste stack top (0=right, 1=middle, 2=left)
public readonly struct Move
{
    public MoveKind Kind { get; }
    public int Loc1 { get; }
    public int Loc2 { get; }
    public Card Card1 { get; }
    public Card Card2 { get; }

    public Move(MoveKind kind, int loc1, int loc2, Card card1, Card card2)
    {
        Kind = kind;
        Loc1 = loc1;
        Loc2 = loc2;
        Card1 = card1;
        Card2 = card2;
    }

    public static Move Deal() => new Move(MoveKind.Deal, -1, -1, default, default);
    public static Move King(int loc, Card c) => new Move(MoveKind.RemoveKing, loc, -1, c, default);
    public static Move Pair(int loc1, Card c1, int loc2, Card c2) =>
        new Move(MoveKind.RemovePair, loc1, loc2, c1, c2);

    public override string ToString()
    {
        return Kind switch
        {
            MoveKind.Deal => "Deal 3",
            MoveKind.RemoveKing => $"Remove King {Card1} from {LocStr(Loc1)}",
            MoveKind.RemovePair => $"Remove pair {Card1} ({LocStr(Loc1)}) + {Card2} ({LocStr(Loc2)})",
            _ => "?",
        };
    }

    public static string LocStr(int loc)
    {
        if (loc < 0) return "-";
        if (loc < 28) return $"pyramid[{loc}]";
        int stk = loc - 100;
        string name = stk switch
        {
            0 => "right",
            1 => "middle",
            2 => "left",
            _ => "?",
        };
        return $"waste[{name}]";
    }
}
