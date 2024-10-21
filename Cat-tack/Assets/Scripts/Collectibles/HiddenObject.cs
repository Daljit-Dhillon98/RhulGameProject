using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenObject : MonoBehaviour
{
    private bool playerIsNear = false;

    // Update is called once per frame
    void Update()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            // Notify the player to handle the interaction (toggle state)
            Player player = FindObjectOfType<Player>();  // Find the player object
            if (player != null)
            {
                player.ToggleHiddenState();  // Let the player handle state toggling
            }
        }
    }

    // Detect when the player is near the hidden object
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
        }
    }

    // Detect when the player leaves the hidden object
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
        }
    }

}
