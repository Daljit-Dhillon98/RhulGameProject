using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroSceneController : MonoBehaviour
{
    public string nextSceneName = "Level";  // Name of the level Scene

    void Update()
    {
        // Check if the spacebar is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Load the next scene
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
