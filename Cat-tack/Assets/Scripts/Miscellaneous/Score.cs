using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score : MonoBehaviour
{
    private int glassWalked = 0;
    private int wrongKey = 0;
    private int time = 0; // In seconds
    private int caught = 0;
    private const int initialScore = 500000;
    private const int timePenalty = 2000; // Penalty every 10 seconds
    private const int actionPenalty = 5000; // Penalty per wrong key or glass walked
    private int currentScore = 0;
    private int highScore = 0;
    public bool countTime;

    private void Start()
    {
        // Start incrementing time only if countTime is true
        if (countTime)
        {
            InvokeRepeating(nameof(IncrementTime), 1f, 1f);
        }

        // Load the high score when the game starts
        LoadHighScore();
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
        int caughtPenalty = caught * 300000;

        currentScore = Mathf.Max(0, timeScore - penalties - caughtPenalty); // Ensure score is not negative

        SaveHighScore();

        return currentScore;
    }

    public void SaveScoreData()
    {
        PlayerPrefs.SetInt("GlassWalked", glassWalked);
        PlayerPrefs.SetInt("WrongKey", wrongKey);
        PlayerPrefs.SetInt("Time", time);
        PlayerPrefs.SetInt("CurrentScore", CalculateTotalScore());
        PlayerPrefs.Save(); // Ensure data is saved
    }

    public void Caught()
    {
        PlayerPrefs.SetInt("Caught", 1);
        caught = 1;
    }

    public void Escaped()
    {
        PlayerPrefs.SetInt("Caught", 0);
        caught = 0;
    }

    public void LoadScoreData()
    {
        glassWalked = PlayerPrefs.GetInt("GlassWalked", 0);
        wrongKey = PlayerPrefs.GetInt("WrongKey", 0);
        time = PlayerPrefs.GetInt("Time", 0);
        caught = PlayerPrefs.GetInt("Caught", 0);
    }

    public void SaveHighScore()
    {
        // Update the high score if the current score exceeds it
        if (currentScore > highScore)
        {
            highScore = currentScore;
            Debug.Log($"Player High Score: {highScore}");
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    public void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    public void ResetHighScore()
    {
        PlayerPrefs.SetInt("HighScore", 0);
        highScore = 0;
    }

    public int GetHighScore()
    {
        return highScore;
    }
}
