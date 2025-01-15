using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    public Transform rootTransform; // Root Transform to rotate (PlayerObject or metarig)
    public Transform targetCamera; // Reference to the camera Transform
    public float rotationSpeed = 5f;

    void Start()
    {
        // Auto-assign the rootTransform if not manually set
        if (rootTransform == null)
        {
            rootTransform = transform; // Default to this object
            Debug.Log("Root Transform not assigned. Defaulting to this object.");
        }
    }

    void Update()
    {
        if (rootTransform != null && targetCamera != null)
        {
            RotateToFaceCamera();
        }
    }

    void RotateToFaceCamera()
    {
        // Get the target camera's rotation
        Quaternion cameraRotation = targetCamera.transform.rotation;

        // Extract the Y-axis from the camera's rotation
        Vector3 euler = cameraRotation.eulerAngles;
        euler.x = 0; // Lock X-axis
        euler.z = 0; // Lock Z-axis
        Quaternion adjustedRotation = Quaternion.Euler(euler);

        // Smoothly rotate the rootTransform to the adjusted rotation
        rootTransform.rotation = Quaternion.Lerp(rootTransform.rotation, adjustedRotation, rotationSpeed * Time.deltaTime);
    }


}

