using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrajectoryVisualiser : MonoBehaviour
{
    public int resolution = 30; // Number of points to draw
    public float timeStep = 0.05f; // Time between each step
    public float gravity = -9.81f; // Custom gravity

    private List<Vector3> trajectoryPoints = new List<Vector3>();
    private bool isDrawing = false; // Flag to control Gizmo rendering

    // Calculate the trajectory and store the points
    public void CalculateTrajectory(Vector3 startPos, Vector3 velocity)
    {
        trajectoryPoints.Clear();
        Vector3 currentPosition = startPos;
        Vector3 currentVelocity = velocity;
        isDrawing = true; // Enable drawing

        for (int i = 0; i < resolution; i++)
        {
            trajectoryPoints.Add(currentPosition);
            currentVelocity.y += gravity * timeStep; // Apply gravity
            currentPosition += currentVelocity * timeStep; // Update position
        }
    }

    public void HideTrajectory()
    {
        isDrawing = false; // Disable drawing
        trajectoryPoints.Clear(); // Clear stored points
    }

    // Custom trajectory rendering without LineRenderer
    private void OnDrawGizmos()
    {
        if (!isDrawing || trajectoryPoints.Count < 2) return; // Don't draw if disabled

        Gizmos.color = Color.red;
        for (int i = 0; i < trajectoryPoints.Count - 1; i++)
        {
            Gizmos.DrawLine(trajectoryPoints[i], trajectoryPoints[i + 1]);
        }
    }
}


