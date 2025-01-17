using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI glassWalkedText;
    [SerializeField] private TextMeshProUGUI wrongKeyText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private int glassWalked;
    private int wrongKey;
    private int time;
    private int score;

    void Start()
    {
        Score scoreManager = FindObjectOfType<Score>();
        if (scoreManager != null)
        {
            // Load score data from PlayerPrefs through the Score class
            scoreManager.LoadScoreData();

            // Retrieve the score data
            glassWalked = PlayerPrefs.GetInt("GlassWalked", 0);
            wrongKey = PlayerPrefs.GetInt("WrongKey", 0);
            time = PlayerPrefs.GetInt("Time", 0);

            // Calculate the total score
            score = scoreManager.CalculateTotalScore();

            // Update UI elements
            UpdateUI();
        }
        else
        {
            Debug.LogError("Score manager instance not found in the scene!");
        }
    }

    private void UpdateUI()
    {
        if (glassWalkedText != null)
            glassWalkedText.text = $"{glassWalked}";

        if (wrongKeyText != null)
            wrongKeyText.text = $"{wrongKey}";

        if (timeText != null)
            timeText.text = $"{time}";

        if (scoreText != null)
            scoreText.text = $"{score}";
    }
}

