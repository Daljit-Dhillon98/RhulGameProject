using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TrajectoryVisualiser : MonoBehaviour
{
    public int resolution = 30; // Number of trajectory points
    public float timeStep = 0.05f; // Time between each step
    public float gravity = -9.81f; // Custom gravity
    public float lineWidth = 0.05f; // Width of the trajectory line
    public Material trajectoryMaterial; // Material for rendering

    private Mesh trajectoryMesh;
    private MeshFilter meshFilter;
    private bool isDrawing = false;
    private List<Vector3> trajectoryPoints = new List<Vector3>();

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        trajectoryMesh = new Mesh();
        trajectoryMesh.name = "Trajectory Mesh"; // Add a name for debugging
        meshFilter.mesh = trajectoryMesh;

        GetComponent<MeshRenderer>().material = trajectoryMaterial;
    }


    public void CalculateTrajectory(Vector3 startPos, Vector3 velocity)
    {
        trajectoryPoints.Clear();
        Vector3 currentPosition = startPos;
        Vector3 currentVelocity = velocity;
        isDrawing = true;

        for (int i = 0; i < resolution; i++)
        {
            trajectoryPoints.Add(transform.InverseTransformPoint(currentPosition)); // Convert to local space
            currentVelocity.y += gravity * timeStep;
            currentPosition += currentVelocity * timeStep;
        }

        UpdateMesh();
    }


    public void HideTrajectory()
    {
        isDrawing = false;
        trajectoryMesh.Clear();
    }

    private void UpdateMesh()
    {
        if (trajectoryPoints.Count < 2)
        {
            Debug.LogWarning("Trajectory update skipped: Not enough points!");
            return;
        }

        int vertexCount = trajectoryPoints.Count * 2;
        int triangleCount = (trajectoryPoints.Count - 1) * 6;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[triangleCount];

        Debug.Log($"Generating trajectory mesh with {trajectoryPoints.Count} points...");

        for (int i = 0; i < trajectoryPoints.Count; i++)
        {
            Vector3 point = trajectoryPoints[i] * 10f; // Scale up the positions
            Vector3 rightOffset = Vector3.right * (lineWidth * 10f);

            vertices[i * 2] = point + rightOffset;
            vertices[i * 2 + 1] = point - rightOffset;
        }

        for (int i = 0; i < trajectoryPoints.Count - 1; i++)
        {
            int startIndex = i * 2;
            int triIndex = i * 6;

            triangles[triIndex] = startIndex;
            triangles[triIndex + 1] = startIndex + 1;
            triangles[triIndex + 2] = startIndex + 2;

            triangles[triIndex + 3] = startIndex + 1;
            triangles[triIndex + 4] = startIndex + 2;
            triangles[triIndex + 5] = startIndex + 3;
        }

        trajectoryMesh.Clear();
        trajectoryMesh.vertices = vertices;
        trajectoryMesh.triangles = triangles;
        trajectoryMesh.RecalculateBounds();
        trajectoryMesh.RecalculateNormals();

        //Force Unity to refresh the mesh
        meshFilter.mesh = null;
        meshFilter.mesh = trajectoryMesh;


        Debug.Log($"Trajectory mesh assigned: {trajectoryMesh.vertexCount} vertices.");
    }
}




