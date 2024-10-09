using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class KeyFactory
{
    public static Collectible CreateRandomKey()
    {
        // Generate a random value (0 for RegularKey, 1 for BoobyTrappedKey)
        int randomValue = UnityEngine.Random.Range(0, 2);  // Random.Range in Unity is inclusive for integers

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
