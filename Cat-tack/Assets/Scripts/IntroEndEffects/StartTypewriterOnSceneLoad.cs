using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartTypewriterOnSceneLoad : MonoBehaviour
{
    private void Start()
    {
        FindObjectOfType<TypewriterManager>().StartTyping();
    }
}