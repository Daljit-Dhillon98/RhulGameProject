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
        Cursor.lockState = CursorLockMode.Locked;
        SceneManager.LoadSceneAsync(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ReturnToMain()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadSceneAsync(0);
    }

    public void LoadScore()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadSceneAsync(3);
    }

    public void LoadDebug()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadSceneAsync(4);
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

    public void LoadWin()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadSceneAsync(5);
    }
}
