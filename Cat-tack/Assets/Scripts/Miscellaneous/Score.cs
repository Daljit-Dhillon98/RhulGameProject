using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    private int glassWalked = 0;
    private int wrongKey = 0;
    private int time = 0; // In seconds
    private int caught = 0;
    private int commonCol = 0;
    private int rareCol = 0;
    private int ultraCol = 0;
    private const int initialScore = 500000;
    private const int timePenalty = 2000; // Penalty every 10 seconds
    private const int actionPenalty = 5000; // Penalty per wrong key or glass walked
    private int currentScore = 0;
    private int highScore = 0;
    public bool countTime;
    private TextMeshProUGUI currentScoreText;
    private System.Action updateLogic;


    private void Awake()
    {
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

    private void IncrementTime()
    {
        time++;
    }

    public void IncrementGlassWalked()
    {
        glassWalked++;
    }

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
        int collectibleBonus = (commonCol * 5000) + (rareCol * 20000) + (ultraCol * 50000);

        this.currentScore = Mathf.Max(0, timeScore - penalties - caughtPenalty + collectibleBonus); // Ensure score is not negative

        SaveHighScore();

        return currentScore;
    }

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
        commonCol = PlayerPrefs.GetInt("commonCol", 0);
        rareCol = PlayerPrefs.GetInt("rareCol", 0);
        ultraCol = PlayerPrefs.GetInt("ultraCol", 0);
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

    public int ShowTotalScore()
    {
        int timeScore = initialScore - (time / 10) * timePenalty;
        int penalties = (glassWalked + wrongKey) * actionPenalty;
        int caughtPenalty = caught * 300000;
        int collectibleBonus = (commonCol * 5000) + (rareCol * 20000) + (ultraCol * 50000);

        return Mathf.Max(0, timeScore - penalties - caughtPenalty + collectibleBonus);
    }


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
