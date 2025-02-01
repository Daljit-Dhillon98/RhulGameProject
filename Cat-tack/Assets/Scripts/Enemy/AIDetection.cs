using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIDetection : MonoBehaviour
{
    public Transform player;
    public float detectionRadius = 10f;
    public AIRoaming aiRoaming;

    private void OnTriggerStay(Collider other)
    {
        // Check if the player is within the detection radius
        if (other.CompareTag("Player"))
        {
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            // Perform a raycast to check if there's a clear line of sight
            if (Physics.Raycast(transform.position, directionToPlayer, out RaycastHit hit, detectionRadius))
            {
                if (hit.collider.CompareTag("Player"))
                {
                    Debug.Log("Player detected with clear line of sight!");

                    // Directly inform AI Roaming that the player is exposed
                    aiRoaming.OnPlayerExposed(player.position);
                }
                else
                {
                    Debug.Log("Player in radius but obstructed by an object.");
                }
            }
        }
    }
}

