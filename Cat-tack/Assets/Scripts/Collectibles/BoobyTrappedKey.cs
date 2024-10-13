using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoobyTrappedKey : Collectible
{
    private AudioSource audioSource;

    public void SetAudio(AudioSource sound)
    {
        this.audioSource = sound;
    }

    public override void Collect()
    {
        Debug.Log("Booby-trapped key collected! Boom!");
        audioSource.Play();

    }
}
