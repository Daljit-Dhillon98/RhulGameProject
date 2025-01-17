using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int glassWalked;
    public int wrongKey;
    public int time;
    public int score;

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

            // Debugging information
            Debug.Log($"Total Score: {score}");
            Debug.Log($"Glass Walked: {glassWalked}");
            Debug.Log($"Wrong Keys: {wrongKey}");
            Debug.Log($"Time: {time} seconds");
        }
        else
        {
            Debug.LogError("Score manager instance not found in the scene!");
        }
    }
}
