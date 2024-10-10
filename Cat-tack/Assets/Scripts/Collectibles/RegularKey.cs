using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegularKey : Collectible
{
    private List<IKeyObserver> observers = new List<IKeyObserver>();

    public void AddObserver(IKeyObserver observer)
    {
        observers.Add(observer);
    }

    public override void Collect()
    {
        Debug.Log("Regular key collected!");
        foreach (var observer in observers)
        {
            observer.OnKeyCollected();
        }
    }
}

