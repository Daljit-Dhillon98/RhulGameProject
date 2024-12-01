using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenObject : MonoBehaviour
{
    public IPlayerInput input;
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
                player.ToggleHiddenState(transform.position);  // Pass this object's position to the player
            }
            else
            {
                Debug.Log("Player obj not found");
            }
        }
    }

    // Detect when the player is near the hidden object
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
        }
    }

    // Detect when the player leaves the hidden object
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
        }
    }

}
