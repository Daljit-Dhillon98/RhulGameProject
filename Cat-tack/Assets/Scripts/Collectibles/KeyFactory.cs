using System;
using System.Collections.Generic;
using UnityEngine;

public static class KeyFactory
{
	public static Collectible CreateRandomKey(String execution)
	{
		// Implemented String check for testing
		int randomValue;
        switch (execution)
        {
            case "normal":
                // Generate a random value (0 for RegularKey, 1 for BoobyTrappedKey)
                randomValue = UnityEngine.Random.Range(0, 2);
                break;

            case "reg":
                randomValue = 0;
                break;

            default:
                randomValue = 1;
                break;
        }

        if (randomValue == 0)
		{
			return new RegularKey();
		}

		return new BoobyTrappedKey();
	}
    private static int regularKeyCount = 0; // Counter for RegularKey instances
    private static readonly int maxRegularKeys = 3; // Maximum allowed RegularKeys
    private static int totalKeysGenerated = 0; // Tracks the total number of keys generated
    private static readonly List<string> symbols = new List<string> { "Water", "Earth", "Fire", "Air" }; // List of possible symbols
    private static readonly List<string> colours = new List<string> { "Red", "Blue", "Green", "Yellow" }; // List of possible colours
    private static readonly List<string> regularKeyCombinations = new List<string>(); // Tracks combinations for RegularKeys
    private static readonly List<string> boobyTrappedKeyCombinations = new List<string>(); // Tracks combinations for BoobyTrappedKeys

    public static Collectible CreateRandomKey()
    {
        // Retrieve all keys currently in the scene
        GameObject[] allKeys = GameObject.FindGameObjectsWithTag("Key");

        // Decide which key to create
        Collectible key = DecideKeyType(allKeys.Length);

        // Assign a unique symbol and colour to the key
        AssignSymbolAndColour(key);

        return key;
    }

    private static Collectible DecideKeyType(int totalKeysInScene)
    {
        // Ensure RegularKeys are forced when the remaining keys must be RegularKeys
        if (totalKeysGenerated >= totalKeysInScene - maxRegularKeys && regularKeyCount < maxRegularKeys)
        {
            regularKeyCount++;
            totalKeysGenerated++; // Updates the total number after the check is done to ensure correct comparisons
            return new RegularKey();
        }

        int randomValue = UnityEngine.Random.Range(0, 2);

        totalKeysGenerated++; // Updates the total number when at the default method of generation

        // Generate RegularKey if below the maximum allowed
        if (regularKeyCount < maxRegularKeys && randomValue == 0)
        {
            regularKeyCount++;
            return new RegularKey();
        }

        // Fallback: Generate BoobyTrappedKey
        return new BoobyTrappedKey();
    }

    private static void AssignSymbolAndColour(Collectible key)
    {
        string symbol, colour;

        // Generate a unique combination of symbol and colour
        do
        {
            symbol = symbols[UnityEngine.Random.Range(0, symbols.Count)];
            colour = colours[UnityEngine.Random.Range(0, colours.Count)];
        }
        while (regularKeyCombinations.Contains($"{symbol}-{colour}") || boobyTrappedKeyCombinations.Contains($"{symbol}-{colour}"));

        // Assign attributes to the key
        key.SetAttributes(symbol, colour);

        // Track the combination based on the key type
        if (key is RegularKey)
        {
            regularKeyCombinations.Add($"{symbol}-{colour}");
        }
        else if (key is BoobyTrappedKey)
        {
            boobyTrappedKeyCombinations.Add($"{symbol}-{colour}");
        }
    }

    public static void ResetRegularKeyCount()
    {
        // Resets the counters and tracked combinations for a new level or scene
        regularKeyCount = 0;
        totalKeysGenerated = 0;
        regularKeyCombinations.Clear();
        boobyTrappedKeyCombinations.Clear();
    }
}
