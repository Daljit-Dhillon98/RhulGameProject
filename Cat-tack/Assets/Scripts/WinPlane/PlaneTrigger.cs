using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlaneTrigger : MonoBehaviour
{
    public string nextSceneName = "WinGame";  // Name of the game over Scene
    public Score score; // Score class attached through inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Set player prefs to escaped to adjust score calculation
            Debug.Log("You escaped!");
            score.Escaped();
            score.SaveScoreData();
            SceneManager.LoadScene(nextSceneName);
        }
    }
}

