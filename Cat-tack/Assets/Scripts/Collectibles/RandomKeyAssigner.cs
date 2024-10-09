using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomKeyAssigner : MonoBehaviour
{
    private Collectible assignedKey;
    private bool playerIsNear = false;  // Track if the player is near the key
    private string type = "normal";
    public IPlayerInput input;



    public void Start()
    {
        // Assign a random key type to this object
        assignedKey = KeyFactory.CreateRandomKey(type);
    }

    public void setType(string type)
    {
        this.type = type;
    }

    // This method allows testing to get the assigned key
    public Collectible GetAssignedKey()
    {
        return assignedKey;
    }

    // This method is responsible for setting player proximity
    public void SetPlayerNear(bool isNear)
    {
        playerIsNear = isNear;
    }
    // Public method to check for key collection (can be called in tests)
    public void CheckForKeyCollection()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            assignedKey.Collect();  // Trigger key collection when spacebar is pressed
            Object.Destroy(this.gameObject);  // Destroys the GameObject to which this script is attached
        }
    }

    // Update calls CheckForKeyCollection during gameplay
    void Update()
    {
        CheckForKeyCollection();
    }

    // Detect when the player enters the key's trigger zone
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetPlayerNear(true);  // Player is near the key
        }
    }

    // Detect when the player leaves the key's trigger zone
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetPlayerNear(false);  // Player is no longer near the key
        }
    }
}
