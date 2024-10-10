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
}
