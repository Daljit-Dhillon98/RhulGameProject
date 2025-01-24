using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class WalkableAreaFilter : MonoBehaviour
{
    public MeshFilter meshFilter; // Assign the mesh filter in the inspector
    public List<int[]> walkableTriangles = new List<int[]>(); // Store walkable triangles (indices)

    [Range(0f, 1f)] public float normalTolerance = 0.01f; // Tolerance for normal checking
    [Range(0f, 1f)] public float padding = 0f; // Padding percentage (0–1)
    public Color debugColor = Color.magenta; // Debug color for visualization

    private Mesh mesh;

    void OnValidate()
    {
        if (meshFilter == null || meshFilter.sharedMesh == null)
            return;

        mesh = meshFilter.sharedMesh; // Use sharedMesh to avoid leaking meshes
        FilterWalkableTriangles();
    }

    void FilterWalkableTriangles()
    {
        if (mesh == null) return;

        walkableTriangles.Clear();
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

        // Calculate the center of the object in world space
        Vector3 meshCenter = Vector3.zero;
        foreach (var vertex in vertices)
        {
            meshCenter += meshFilter.transform.TransformPoint(vertex);
        }
        meshCenter /= vertices.Length; // Average position of all vertices

        Gizmos.color = debugColor;

        foreach (int[] triangle in walkableTriangles)
        {
            // Transform triangle vertices to world space
            Vector3 v0 = meshFilter.transform.TransformPoint(vertices[triangle[0]]);
            Vector3 v1 = meshFilter.transform.TransformPoint(vertices[triangle[1]]);
            Vector3 v2 = meshFilter.transform.TransformPoint(vertices[triangle[2]]);

            // Move vertices towards the mesh center based on padding
            v0 = Vector3.Lerp(v0, meshCenter, padding);
            v1 = Vector3.Lerp(v1, meshCenter, padding);
            v2 = Vector3.Lerp(v2, meshCenter, padding);

            // Draw the padded triangle edges
            Gizmos.DrawLine(v0, v1);
            Gizmos.DrawLine(v1, v2);
            Gizmos.DrawLine(v2, v0);

            // Optionally, draw the mesh center as a reference point
            Gizmos.DrawSphere(meshCenter, 0.1f);
        }
    }

}



