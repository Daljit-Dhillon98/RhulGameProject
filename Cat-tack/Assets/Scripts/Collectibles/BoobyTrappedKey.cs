using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoobyTrappedKey : Collectible
{
    private List<IKeyObserver> observers = new List<IKeyObserver>();
    private AudioSource audioSource;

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
        Debug.Log("Booby-trapped key collected! YOU'VE BEEN EXPOSED!");
        Debug.Log($"Booby-trapped key collected! YOU'VE BEEN EXPOSED! Symbol: {Symbol}, Colour: {Colour}");
        foreach (var observer in observers)
        {
            observer.OnKeyCollected();
        }
    }
}
