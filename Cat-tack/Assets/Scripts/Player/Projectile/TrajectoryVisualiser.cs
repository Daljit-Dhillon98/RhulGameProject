using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TrajectoryVisualiser : MonoBehaviour
{
    public int resolution = 30; // Number of trajectory points
    public float gravity = -9.81f; // Custom gravity
    public float lineWidth = 0.05f; // Width of the trajectory line
    public Material trajectoryMaterial;
    public float heightOffset = -0.05f;

    private Mesh trajectoryMesh;
    private MeshFilter meshFilter;
    private bool isDrawing = false;
    private List<Vector3> trajectoryPoints = new List<Vector3>();

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        trajectoryMesh = new Mesh();
        trajectoryMesh.name = "Trajectory Mesh";
        meshFilter.mesh = trajectoryMesh;

        GetComponent<MeshRenderer>().material = trajectoryMaterial;
    }

    public void CalculateTrajectory(Vector3 startPos, Vector3 velocity)
    {
        trajectoryPoints.Clear();
        Vector3 currentPosition = startPos;
        Vector3 currentVelocity = velocity;
        isDrawing = true;

        float simulationTimeStep = Time.fixedDeltaTime; // Match Unity's physics timestep

        trajectoryPoints.Add(transform.InverseTransformPoint(currentPosition)); // First point

        for (int i = 1; i < resolution; i++) // Start at 1 to avoid duplicate first point
        {
            currentVelocity.y += gravity * simulationTimeStep; // Apply gravity
            currentPosition += currentVelocity * simulationTimeStep; // Update position
            trajectoryPoints.Add(transform.InverseTransformPoint(currentPosition));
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
        if (trajectoryPoints.Count < 2) return;

        int vertexCount = trajectoryPoints.Count * 2;
        int triangleCount = (trajectoryPoints.Count - 1) * 6;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[triangleCount];

        Vector3 heightOffsetVector = new Vector3(0, heightOffset, 0); // Adjustable height offset

        for (int i = 0; i < trajectoryPoints.Count; i++)
        {
            Vector3 point = trajectoryPoints[i] + heightOffsetVector; // Apply height offset
            Vector3 rightOffset = Vector3.right * lineWidth;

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

        // Force Unity to refresh the mesh
        meshFilter.mesh = null;
        meshFilter.mesh = trajectoryMesh;
    }
}
