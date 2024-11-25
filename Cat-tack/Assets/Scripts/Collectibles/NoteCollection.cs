using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteCollection : MonoBehaviour
{
    public IPlayerInput input;
    private bool playerIsNear = false;

    // Update is called once per frame
    void Update()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            Destroy(gameObject);  // Destroys the GameObject to which this script is attached
        }
    }

    // Detect when the player is near the note object
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
        }
    }

    // Detect when the player leaves the note object
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
        }
    }

}
