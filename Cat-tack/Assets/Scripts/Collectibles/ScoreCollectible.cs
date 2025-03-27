using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCollectible : Collectible
{
    private AudioSource audioSource;
    private Score score;
    public int scoreValue = 1000;

    public void SetAudio(AudioSource sound)
    {
        this.audioSource = sound;
    }

    public void SetScore(Score score)
    {
        this.score = score;
    }

    public override void Collect()
    {
        if (audioSource != null)
            audioSource.Play();

        Debug.Log($"Score collectible collected! +{scoreValue} points.");
        score.IncrementGlassWalked(); // Or create a new method like IncrementScoreCollectibles if you'd prefer.

        // Destroy the visual GameObject elsewhere (in the assigner)
    }
}
