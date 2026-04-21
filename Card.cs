using System;

namespace PyramidSolver;

public enum Suit : byte
{
    Spades = 0,
    Clubs = 1,
    Diamonds = 2,
    Hearts = 3,
}

public readonly struct Card : IEquatable<Card>
{
    public byte Rank { get; }
    public Suit Suit { get; }

    public Card(byte rank, Suit suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public static bool TryParse(string token, out Card card)
    {
        card = default;
        if (token.Length != 2) return false;

        byte rank = token[0] switch
        {
            'A' => 1,
            '2' => 2, '3' => 3, '4' => 4, '5' => 5, '6' => 6,
            '7' => 7, '8' => 8, '9' => 9,
            'T' => 10, 'J' => 11, 'Q' => 12, 'K' => 13,
            _ => 0,
        };
        if (rank == 0) return false;

        Suit suit;
        switch (token[1])
        {
            case 's': suit = Suit.Spades; break;
            case 'c': suit = Suit.Clubs; break;
            case 'd': suit = Suit.Diamonds; break;
            case 'h': suit = Suit.Hearts; break;
            default: return false;
        }

        card = new Card(rank, suit);
        return true;
    }

    public static Card Parse(string token)
    {
        if (!TryParse(token, out var c))
            throw new FormatException($"Invalid card token: '{token}'");
        return c;
    }

    public int Id => (Rank - 1) * 4 + (int)Suit;

    public override string ToString()
    {
        string r = Rank switch
        {
            1 => "A", 10 => "T", 11 => "J", 12 => "Q", 13 => "K",
            _ => Rank.ToString(),
        };
        char s = Suit switch
        {
            Suit.Spades => 's',
            Suit.Clubs => 'c',
            Suit.Diamonds => 'd',
            Suit.Hearts => 'h',
            _ => '?',
        };
        return r + s;
    }

    public bool Equals(Card o) => Rank == o.Rank && Suit == o.Suit;
    public override bool Equals(object? obj) => obj is Card c && Equals(c);
    public override int GetHashCode() => Id;
    public static bool operator ==(Card a, Card b) => a.Equals(b);
    public static bool operator !=(Card a, Card b) => !a.Equals(b);
}
