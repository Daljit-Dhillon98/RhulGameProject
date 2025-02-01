using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrajectoryVisualiser : MonoBehaviour
{
    public int resolution = 30;
    public float timeStep = 0.05f;
    public float gravity = -9.81f;
    public Material trajectoryMaterial;

    private LineRenderer lineRenderer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.material = trajectoryMaterial;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
    }

    public void CalculateTrajectory(Vector3 startPos, Vector3 velocity)
    {
        lineRenderer.positionCount = resolution;
        Vector3 currentPosition = startPos;
        Vector3 currentVelocity = velocity;

        for (int i = 0; i < resolution; i++)
        {
            lineRenderer.SetPosition(i, currentPosition);
            currentVelocity.y += gravity * timeStep;
            currentPosition += currentVelocity * timeStep;
        }
    }

    public void HideTrajectory()
    {
        lineRenderer.positionCount = 0; // Hide the line
    }
}



