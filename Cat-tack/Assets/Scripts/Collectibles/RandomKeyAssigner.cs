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

        // Try to find the door GameObject in the scene
        GameObject doorObject = GameObject.Find("Door");

        if (doorObject == null)
        {
            Debug.Log("Door GameObject not found in the scene!");
            return;  // Exit the method if the Door object isn't found
        }

        Door door = doorObject.GetComponent<Door>();

        if (door == null)
        {
            Debug.Log("Door component not found on the 'Door' GameObject!");
            return;  // Exit the method if the Door component isn't found
        }

        if (assignedKey is RegularKey regularKey)
        {
            Debug.Log("Adding door as observer to RegularKey");
            regularKey.AddObserver(door);
        }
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
            Destroy(gameObject);  // Destroys the GameObject to which this script is attached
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
