using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverToSceneLoad : MonoBehaviour
{
    public MainMenu mainMenu;

    private void Start()
    {
        if (mainMenu != null)
        {
            mainMenu.LoadScoreWithDelay();
        }
        else
        {
            Debug.LogError("MainMenu reference is missing. Please assign it in the Inspector.");
        }
    }

}
