using System;
using System.Collections.Generic;
using System.IO;

namespace PyramidSolver;

public class Game
{
    public const int PyramidSize = 28;
    public const int DeckSize = 52;
    public const int StockSize = DeckSize - PyramidSize;

    public Card[] Pyramid { get; }
    public Card[] Stock { get; }

    public static readonly int[] LeftChild = new int[PyramidSize];
    public static readonly int[] RightChild = new int[PyramidSize];

    static Game()
    {
        for (int i = 0; i < PyramidSize; i++)
        {
            int row = 0;
            while ((row + 1) * (row + 2) / 2 <= i) row++;
            int col = i - row * (row + 1) / 2;
            if (row == 6)
            {
                LeftChild[i] = -1;
                RightChild[i] = -1;
            }
            else
            {
                int bas = (row + 1) * (row + 2) / 2;
                LeftChild[i] = bas + col;
                RightChild[i] = bas + col + 1;
            }
        }
    }

    public Game(Card[] pyramid, Card[] stock)
    {
        Pyramid = pyramid;
        Stock = stock;
    }

    public static Game LoadFromFile(string path)
    {
        var text = File.ReadAllText(path);
        var tokens = text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        var cards = new List<Card>(DeckSize);
        foreach (var token in tokens)
        {
            if (Card.TryParse(token, out var c))
                cards.Add(c);
        }

        ValidateDeck(cards);

        var pyramid = new Card[PyramidSize];
        var stock = new Card[StockSize];
        for (int i = 0; i < PyramidSize; i++) pyramid[i] = cards[i];
        for (int i = 0; i < StockSize; i++) stock[i] = cards[PyramidSize + i];
        return new Game(pyramid, stock);
    }

    private static void ValidateDeck(List<Card> cards)
    {
        if (cards.Count != DeckSize)
            throw new FormatException($"Expected {DeckSize} cards, got {cards.Count}");

        var seen = new bool[DeckSize];
        foreach (var c in cards)
        {
            if (c.Rank < 1 || c.Rank > 13)
                throw new FormatException($"Invalid rank in card: {c}");
            int id = c.Id;
            if (seen[id])
                throw new FormatException($"Duplicate card in file: {c}");
            seen[id] = true;
        }

        for (int id = 0; id < DeckSize; id++)
        {
            if (!seen[id])
            {
                byte rank = (byte)(id / 4 + 1);
                var suit = (Suit)(id % 4);
                throw new FormatException($"Missing card from deck: {new Card(rank, suit)}");
            }
        }
    }

}
