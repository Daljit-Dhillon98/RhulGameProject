using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CollectibleFactory
{
    public static Collectible CreateCollectible(string type)
    {
        switch (type)
        {
            case "RegularKey":
                return new RegularKey();
            case "BoobyTrappedKey":
                return new BoobyTrappedKey();
            default:
                throw new ArgumentException("Unknown collectible type");
        }
    }
}
