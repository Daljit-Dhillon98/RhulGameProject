using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCollectible : Collectible
{
    private AudioSource audioSource;
    private Score score;
    private string scoreColType;

    // Assigns the audio source to be played upon collection.
    public void SetAudio(AudioSource sound)
    {
        this.audioSource = sound;
    }

    // Assigns the Score system this collectible will interact with.
    public void SetScore(Score score)
    {
        this.score = score;
    }

    // Sets the collectible type used to determine scoring logic.
    public void SetScoreType(string type)
    {
        this.scoreColType = type;
    }

    // Triggers collection behavior: plays sound and updates score.
    public override void Collect()
    {
        if (audioSource != null)
            audioSource.Play();

        score.IncrementScoreCollectible(scoreColType);
    }
}