using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverIntro : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        LoadDelay();
    }

    public float overToIntroDelay = 10f;  // Delay to load main menu
    public float elapsed; // Tracks elapsed time

    public void MainScreen()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void LoadDelay()
    {
        elapsed = 0f;

        while (elapsed < overToIntroDelay)
        {
            elapsed += Time.deltaTime;
        }

        MainScreen();
    }
}
