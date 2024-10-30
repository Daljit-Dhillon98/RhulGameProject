using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // The player's transform
    public Vector3 offset;            // Offset from the player
    public float mouseSensitivity = 400f;  // Sensitivity for mouse movement

    private float pitch = 0f;         // Vertical rotation (up and down)
    private float yaw = 0f;           // Horizontal rotation (left and right)

    void Start()
    {
        // Calculate the initial offset based on the camera's starting position relative to the player
        offset = transform.position - player.position;

        // Lock the cursor to the game window (optional, for FPS-like camera control)
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        // Get mouse input for camera rotation
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Update the yaw and pitch based on mouse movement
        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -45f, 45f);  // Limit pitch to avoid flipping the camera

        // Calculate the target position of the camera based on the player's position and offset
        Vector3 targetPosition = player.position + offset;

        // Apply the camera's position and rotation
        transform.position = targetPosition;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
