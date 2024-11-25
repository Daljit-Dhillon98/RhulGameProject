using System;
using System.Collections.Generic;
using UnityEngine;

public static class KeyFactory
{
    private static int regularKeyCount = 0; // Counter for RegularKey instances
    private static readonly int maxRegularKeys = 3; // Maximum allowed RegularKeys
    private static int totalKeysGenerated = 0; // Tracks the total number of keys generated
    private static readonly List<string> symbols = new List<string> { "Water", "Earth", "Fire", "Air" }; // List of possible symbols
    private static readonly List<string> colours = new List<string> { "Red", "Blue", "Green", "Yellow" }; // List of possible colours
    private static readonly List<string> regularKeyCombinations = new List<string>(); // Tracks combinations for RegularKeys
    private static readonly List<string> boobyTrappedKeyCombinations = new List<string>(); // Tracks combinations for BoobyTrappedKeys

    // Event to notify when all regular keys are generated
    public static event Action OnAllRegularKeysGenerated;

    public static Collectible CreateRandomKey()
    {
        GameObject[] allKeys = GameObject.FindGameObjectsWithTag("Key");
        Collectible key = DecideKeyType(allKeys.Length);
        AssignSymbolAndColour(key);

        // Check if all regular keys are generated
        if (regularKeyCount == maxRegularKeys)
        {
            OnAllRegularKeysGenerated?.Invoke(); // Trigger the event
        }

        return key;
    }

    private static Collectible DecideKeyType(int totalKeysInScene)
    {
        if (totalKeysGenerated >= totalKeysInScene - maxRegularKeys && regularKeyCount < maxRegularKeys)
        {
            regularKeyCount++;
            totalKeysGenerated++;
            return new RegularKey();
        }

        int randomValue = UnityEngine.Random.Range(0, 2);
        totalKeysGenerated++;

        if (regularKeyCount < maxRegularKeys && randomValue == 0)
        {
            regularKeyCount++;
            return new RegularKey();
        }

        return new BoobyTrappedKey();
    }

    private static void AssignSymbolAndColour(Collectible key)
    {
        string symbol, colour;

        do
        {
            symbol = symbols[UnityEngine.Random.Range(0, symbols.Count)];
            colour = colours[UnityEngine.Random.Range(0, colours.Count)];
        }
        while (regularKeyCombinations.Contains($"{symbol}-{colour}") || boobyTrappedKeyCombinations.Contains($"{symbol}-{colour}"));

        key.SetAttributes(symbol, colour);

        if (key is RegularKey)
        {
            regularKeyCombinations.Add($"{symbol}-{colour}");
        }
        else if (key is BoobyTrappedKey)
        {
            boobyTrappedKeyCombinations.Add($"{symbol}-{colour}");
        }
    }

    public static List<string> GetRegularKeyCombinations()
    {
        return regularKeyCombinations;
    }
}
