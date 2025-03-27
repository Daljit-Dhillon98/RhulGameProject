using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCollectible : Collectible
{
    private AudioSource audioSource;
    private Score score;
    private string scoreColType;

    public void SetAudio(AudioSource sound)
    {
        this.audioSource = sound;
    }

    public void SetScore(Score score)
    {
        this.score = score;
    }

    public void SetScoreType(string type)
    {
        this.scoreColType = type;
    }

    public override void Collect()
    {
        if (audioSource != null)
            audioSource.Play();

        score.IncrementScoreCollectible(scoreColType); // Or create a new method like IncrementScoreCollectibles if you'd prefer.

        // Destroy the visual GameObject elsewhere (in the assigner)
    }
}