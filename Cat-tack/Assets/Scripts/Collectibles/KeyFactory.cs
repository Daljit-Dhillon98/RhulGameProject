using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class KeyFactory
{
    private static int regularKeyCount = 0; // Counter for RegularKey instances
    private static readonly int maxRegularKeys = 3; // Maximum allowed RegularKeys

    public static Collectible CreateRandomKey(string execution)
    {
        int randomValue;

        // Implemented string check for testing
        switch (execution)
        {
            case "normal":
                // Always generate a key randomly between RegularKey and BoobyTrappedKey
                randomValue = UnityEngine.Random.Range(0, 2);
                break;

            case "reg":
                // Force RegularKey creation
                randomValue = 0;
                break;

            default:
                // Default to BoobyTrappedKey creation
                randomValue = 1;
                break;
        }

        // Ensure only 3 RegularKeys are generated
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
        // Resets the counter for a new level or scene
        regularKeyCount = 0;
    }
}
