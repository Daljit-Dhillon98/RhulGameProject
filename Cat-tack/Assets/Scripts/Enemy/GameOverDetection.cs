using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverDetection : MonoBehaviour
{
    public string nextSceneName = "GameOver";  // Name of the game over Scene
    public Score score; // Score class attached through inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Temp code that will lead to the game over logic
            Debug.Log("Game over! You were caught");
            score.Caught();
            score.SaveScoreData();
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
