using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    // Penalty tracking
    private int glassWalked = 0;
    private int wrongKey = 0;
    private int time = 0; // In seconds
    private int caught = 0;

    // Collectible counts
    private int commonCol = 0;
    private int rareCol = 0;
    private int ultraCol = 0;

    // Score config constants
    private const int initialScore = 500000;
    private const int timePenalty = 2000; // Penalty every 10 seconds
    private const int actionPenalty = 5000; // Penalty per wrong key or glass walked

    // Runtime score tracking
    private int currentScore = 0;
    private int highScore = 0;

    // Toggle to enable time tracking
    public bool countTime;

    // UI references
    private TextMeshProUGUI currentScoreText;
    private System.Action updateLogic;


    private void Awake()
    {
        // Try to find the current score text in the UI
        GameObject scoreObj = GameObject.Find("Canvas/NoteUI/CurrentScore");

        if (scoreObj != null)
        {
            currentScoreText = scoreObj.GetComponent<TextMeshProUGUI>();
            updateLogic = () => ShowCurrent();
        }
    }

    private void Update()
    {
        updateLogic?.Invoke(); // Only updates text if delegate is set
    }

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

    // Increments the internal time counter by 1 second.
    private void IncrementTime()
    {
        time++;
    }

    // Adds to the glass walked penalty counter.
    public void IncrementGlassWalked()
    {
        glassWalked++;
    }

    // Increases collectible counts based on the type.
    public void IncrementScoreCollectible(string type)
    {
        switch (type) {
            case ("Rare"):
                rareCol++;
                break;
            case ("Ultra"):
                ultraCol++;
                break;
            default:
                commonCol++;
                break;
        }
    }

    // Adds to the wrong key penalty counter.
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

    /// <summary>
    /// Calculates and returns the current total score.
    /// Also updates the internal currentScore and saves high score if needed.
    /// </summary>
    public int CalculateTotalScore()
    {
        int timeScore = initialScore - (time / 10) * timePenalty;
        int penalties = (glassWalked + wrongKey) * actionPenalty;
        int caughtPenalty = caught * 300000;
        int collectibleBonus = (commonCol * 5000) + (rareCol * 20000) + (ultraCol * 50000);

        this.currentScore = Mathf.Max(0, timeScore - penalties - caughtPenalty + collectibleBonus); // Ensure score is not negative

        SaveHighScore();

        return currentScore;
    }

    // Saves all score-related data to PlayerPrefs.
    public void SaveScoreData()
    {
        PlayerPrefs.SetInt("GlassWalked", glassWalked);
        PlayerPrefs.SetInt("WrongKey", wrongKey);
        PlayerPrefs.SetInt("Time", time);
        PlayerPrefs.SetInt("commonCol", commonCol);
        PlayerPrefs.SetInt("rareCol", rareCol);
        PlayerPrefs.SetInt("ultraCol", ultraCol);
        PlayerPrefs.SetInt("CurrentScore", CalculateTotalScore());
        PlayerPrefs.Save(); // Ensure data is saved
    }

    // Flags the player as caught and saves the status.
    public void Caught()
    {
        PlayerPrefs.SetInt("Caught", 1);
        caught = 1;
    }

    // Flags the player as having escaped.
    public void Escaped()
    {
        PlayerPrefs.SetInt("Caught", 0);
        caught = 0;
    }

    // Loads all score-related data from PlayerPrefs.
    public void LoadScoreData()
    {
        glassWalked = PlayerPrefs.GetInt("GlassWalked", 0);
        wrongKey = PlayerPrefs.GetInt("WrongKey", 0);
        time = PlayerPrefs.GetInt("Time", 0);
        caught = PlayerPrefs.GetInt("Caught", 0);
        commonCol = PlayerPrefs.GetInt("commonCol", 0);
        rareCol = PlayerPrefs.GetInt("rareCol", 0);
        ultraCol = PlayerPrefs.GetInt("ultraCol", 0);
    }

    // Saves a new high score if the current score exceeds the previous best.
    public void SaveHighScore()
    {
        if (currentScore > highScore)
        {
            highScore = currentScore;
            Debug.Log($"Player High Score: {highScore}");
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    // Loads the previously saved high score.
    public void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    // Resets the high score to zero.
    public void ResetHighScore()
    {
        PlayerPrefs.SetInt("HighScore", 0);
        highScore = 0;
    }

    public int GetHighScore()
    {
        return highScore;
    }

    // Calculates the current score but does not update internal state or save anything.
    public int ShowTotalScore()
    {
        int timeScore = initialScore - (time / 10) * timePenalty;
        int penalties = (glassWalked + wrongKey) * actionPenalty;
        int caughtPenalty = caught * 300000;
        int collectibleBonus = (commonCol * 5000) + (rareCol * 20000) + (ultraCol * 50000);

        return Mathf.Max(0, timeScore - penalties - caughtPenalty + collectibleBonus);
    }

    // Updates the on-screen score text if the score has changed.
    public void ShowCurrent()
    {
        int newScore = ShowTotalScore();

        if (newScore != currentScore)
        {
            currentScore = newScore;
            currentScoreText.text = $"Current Score: {currentScore}";
            Debug.Log($"Player Current Score: {currentScore}");
        }
    }


}
