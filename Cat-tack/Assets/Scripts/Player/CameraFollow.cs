using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // The player's transform
    public Vector3 offset;            // Offset from the player

    void Start()
    {
        // Calculate the initial offset based on the camera's starting position relative to the player
        offset = transform.position - player.position;
    }

    void LateUpdate()
    {
        // Keep the camera at the offset distance but ignore the player's rotation
        Vector3 targetPosition = player.position + offset;
        transform.position = targetPosition;
    }
}
