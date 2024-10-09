using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoobyTrappedKey : Collectible
{
    public override void Collect()
    {
        Debug.Log("Booby-trapped key collected! Boom!");
        // Implement booby-trap behavior here

    }
}
