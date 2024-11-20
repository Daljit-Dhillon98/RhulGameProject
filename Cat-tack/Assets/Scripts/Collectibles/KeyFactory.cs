using System;
using UnityEngine;

public static class KeyFactory
{
    private static int regularKeyCount = 0; // Counter for RegularKey instances
    private static readonly int maxRegularKeys = 3; // Maximum allowed RegularKeys
    private static int totalKeysGenerated = 0; // Tracks the total number of keys generated

    public static Collectible CreateRandomKey()
    {
        // Retrieve all keys currently in the scene
        GameObject[] allKeys = GameObject.FindGameObjectsWithTag("Key");

        // Ensure RegularKeys are forced when the remaining keys must be RegularKeys
        if (totalKeysGenerated >= allKeys.Length - maxRegularKeys && regularKeyCount < maxRegularKeys)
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

        // Fallback: If max RegularKeys reached, always generate BoobyTrappedKey
        return new BoobyTrappedKey();
    }

    public static void ResetRegularKeyCount()
    {
        // Resets the counters for a new level or scene
        regularKeyCount = 0;
        totalKeysGenerated = 0;
    }
}
