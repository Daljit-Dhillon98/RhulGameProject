using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegularKey : Collectible
{
    private List<IKeyObserver> observers = new List<IKeyObserver>();
    private AudioSource audioSource; // Audio associated with key

    public void AddObserver(IKeyObserver observer)
    {
        observers.Add(observer);
    }

    public void SetAudio(AudioSource sound)
    {
        this.audioSource = sound;
    }

    public override void Collect()
    {
        audioSource.Play();
        Debug.Log("Regular key collected!");
        Debug.Log($"Regular key collected! Symbol: {Symbol}, Colour: {Colour}");
        foreach (var observer in observers)
        {
            observer.OnKeyCollected();
        }
    }
}