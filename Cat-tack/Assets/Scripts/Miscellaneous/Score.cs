using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score : MonoBehaviour
{
    private int glassWalked = 0;
    private int wrongKey = 0;
    private int time = 0; // In seconds
    private const int initialScore = 500000;
    private const int timePenalty = 2000; // Penalty every 10 seconds
    private const int actionPenalty = 5000; // Penalty per wrong key or glass walked
    public bool countTime;

    private void Start()
    {
        // Start incrementing time only if countTime is true
        if (countTime)
        {
            InvokeRepeating(nameof(IncrementTime), 1f, 1f);
        }
    }

    private void IncrementTime()
    {
        time++;
    }

    public void IncrementGlassWalked()
    {
        glassWalked++;
    }

    public void IncrementWrongKey()
    {
        wrongKey++;
    }

    public int GetGlassWalked()
    {
        return glassWalked;
    }

    public int GetWrongKey()
    {
        return wrongKey;
    }

    public int GetTime()
    {
        return time;
    }

    public int CalculateTotalScore()
    {
        int timeScore = initialScore - (time / 10) * timePenalty;
        int penalties = (glassWalked + wrongKey) * actionPenalty;

        return Mathf.Max(0, timeScore - penalties); // Ensure score is not negative
    }
}
