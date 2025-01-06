using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenGlass : MonoBehaviour
{
    // Reference to the player object
    private Player player;

    private void Start()
    {
        // Find the player in the scene
        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("Player object not found in the scene.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the broken glass path
        if (other.CompareTag("Player") && player != null)
        {
            // Transition the player to the exposed state
            player.SetState(new PlayerExposedState());

            // Optionally, add sound or visual effects here
            Debug.Log("Player walked on broken glass and is now exposed!");
        }
    }
}
