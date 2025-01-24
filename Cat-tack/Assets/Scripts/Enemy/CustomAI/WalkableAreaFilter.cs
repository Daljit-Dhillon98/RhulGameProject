using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkableAreaFilter : MonoBehaviour
{
    public MeshFilter meshFilter; // Assign the mesh filter in the inspector
    public List<int[]> walkableTriangles = new List<int[]>(); // Store walkable triangles (indices)

    [Range(0f, 1f)] public float normalTolerance = 0.01f; // Tolerance for normal checking
    public Color debugColor = Color.magenta; // Color for visualizing walkable triangles

    private Mesh mesh; // Cached mesh for Gizmos

    void Start()
    {
        if (meshFilter == null)
        {
            Debug.LogError("MeshFilter is not assigned!");
            return;
        }

        mesh = meshFilter.mesh;
        FilterWalkableTriangles();
    }

    void FilterWalkableTriangles()
    {
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        for (int i = 0; i < triangles.Length; i += 3)
        {
            // Get the vertices of the triangle
            Vector3 v0 = vertices[triangles[i]];
            Vector3 v1 = vertices[triangles[i + 1]];
            Vector3 v2 = vertices[triangles[i + 2]];

            // Calculate the normal of the triangle
            Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;

            // Check if the normal is approximately (0, 1, 0)
            if (Vector3.Dot(normal, Vector3.up) >= 1f - normalTolerance)
            {
                // Store the triangle indices if it's walkable
                walkableTriangles.Add(new int[] { triangles[i], triangles[i + 1], triangles[i + 2] });
            }
        }

        Debug.Log($"Found {walkableTriangles.Count} walkable triangles.");
    }

    void OnDrawGizmos()
    {
        if (walkableTriangles == null || mesh == null)
            return;

        Vector3[] vertices = mesh.vertices;

        // Draw each walkable triangle
        Gizmos.color = debugColor;
        foreach (int[] triangle in walkableTriangles)
        {
            Vector3 v0 = meshFilter.transform.TransformPoint(vertices[triangle[0]]);
            Vector3 v1 = meshFilter.transform.TransformPoint(vertices[triangle[1]]);
            Vector3 v2 = meshFilter.transform.TransformPoint(vertices[triangle[2]]);

            // Draw the edges of the triangle
            Gizmos.DrawLine(v0, v1);
            Gizmos.DrawLine(v1, v2);
            Gizmos.DrawLine(v2, v0);

            // Optionally, draw the center of the triangle
            Vector3 center = (v0 + v1 + v2) / 3f;
            Gizmos.DrawSphere(center, 0.1f);
        }
    }

    void OnValidate()
    {
        if (meshFilter == null || meshFilter.sharedMesh == null)
            return;

        if (!Application.isPlaying) // Ensure we're not running this during Play Mode
        {
            mesh = meshFilter.sharedMesh;
            FilterWalkableTriangles();
        }
    }
}


