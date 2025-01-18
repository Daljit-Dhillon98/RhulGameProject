using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public float LoadTime;

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ReturnToMain()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void LoadScore()
    {
        SceneManager.LoadSceneAsync(3);
    }

    // Method to trigger LoadScore after a delay
    public void LoadScoreWithDelay()
    {
        StartCoroutine(LoadScoreAfterDelay(LoadTime)); // 3 seconds delay
    }

    private IEnumerator LoadScoreAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadScore(); // Call the existing LoadScore method
    }
}
