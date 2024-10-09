using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class KeyFactory
{
    public static Collectible CreateRandomKey(String execution)
    {
        // Implemented String check for testing
        int randomValue;
        if (execution == "normal") {
            // Generate a random value (0 for RegularKey, 1 for BoobyTrappedKey)
            randomValue = UnityEngine.Random.Range(0, 2);  // Random.Range in Unity is inclusive for integers
        } else if (execution == "reg") {
            randomValue = 0;
        }
        else { randomValue = 1; }

        if (randomValue == 0)
        {
            return new RegularKey();
        }
        else
        {
            return new BoobyTrappedKey();
        }
    }
}
