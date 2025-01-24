using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.ProBuilder; // ProBuilder API
using UnityEngine.ProBuilder.MeshOperations;
using System.Collections.Generic;

public class WalkableGraphGenerator : MonoBehaviour
{
    public WalkableAreaFilter walkableAreaFilter; // Reference to your walkable area filter
    public Graph walkableGraph = new Graph();

    // Debug settings
    public Color nodeColor = Color.blue; // Color for graph nodes
    public Color edgeColor = Color.cyan; // Color for edges between nodes
    public float nodeRadius = 0.2f; // Radius of nodes in the debug view

    public void GenerateGraph()
    {
        walkableGraph.nodes.Clear();

        // Find all objects with WalkableAreaFilter
        WalkableAreaFilter[] walkableAreas = FindObjectsOfType<WalkableAreaFilter>();
        List<Vector3> combinedVertices = new List<Vector3>();
        List<int> combinedTriangles = new List<int>();

        foreach (var area in walkableAreas)
        {
            // Check for ProBuilderMesh
            var proBuilderMesh = area.GetComponent<ProBuilderMesh>();
            if (proBuilderMesh != null)
            {
                ExtractProBuilderMeshData(proBuilderMesh, combinedVertices, combinedTriangles);
                continue;
            }

            // Fall back to standard MeshFilter
            MeshFilter meshFilter = area.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                ExtractStandardMeshData(meshFilter, area, combinedVertices, combinedTriangles);
            }
        }

        if (combinedVertices.Count == 0 || combinedTriangles.Count == 0)
        {
            Debug.LogError("No walkable mesh data found!");
            return;
        }

        // Generate nodes from combined mesh data
        Dictionary<Vector3, GraphNode> nodeLookup = new Dictionary<Vector3, GraphNode>();

        for (int i = 0; i < combinedTriangles.Count; i += 3)
        {
            Vector3 v0 = combinedVertices[combinedTriangles[i]];
            Vector3 v1 = combinedVertices[combinedTriangles[i + 1]];
            Vector3 v2 = combinedVertices[combinedTriangles[i + 2]];
            Vector3 centroid = (v0 + v1 + v2) / 3f;

            // Create or reuse a node for the centroid
            if (!nodeLookup.TryGetValue(centroid, out GraphNode node))
            {
                node = new GraphNode(centroid);
                nodeLookup[centroid] = node;
                walkableGraph.AddNode(node);
            }

            foreach (Vector3 vertex in new[] { v0, v1, v2 })
            {
                if (!nodeLookup.TryGetValue(vertex, out GraphNode neighbor))
                {
                    neighbor = new GraphNode(vertex);
                    nodeLookup[vertex] = neighbor;
                    walkableGraph.AddNode(neighbor);
                }
                walkableGraph.ConnectNodes(node, neighbor);
            }
        }

        Debug.Log($"Generated graph with {walkableGraph.nodes.Count} nodes.");
    }

    private void ExtractStandardMeshData(MeshFilter meshFilter, WalkableAreaFilter areaFilter, List<Vector3> vertices, List<int> triangles)
    {
        Mesh mesh = meshFilter.sharedMesh;
        if (mesh == null) return;

        Vector3[] localVertices = mesh.vertices;

        // Transform vertices to world space
        for (int i = 0; i < localVertices.Length; i++)
        {
            vertices.Add(meshFilter.transform.TransformPoint(localVertices[i]));
        }

        // Use pre-filtered walkable triangles from WalkableAreaFilter
        foreach (var triangle in areaFilter.walkableTriangles)
        {
            triangles.Add(triangle[0]);
            triangles.Add(triangle[1]);
            triangles.Add(triangle[2]);
        }
    }


    private void ExtractProBuilderMeshData(ProBuilderMesh proBuilderMesh, List<Vector3> vertices, List<int> triangles)
    {
        // Convert the IList<Vector3> positions to an array
        Vector3[] localVertices = new Vector3[proBuilderMesh.positions.Count];
        proBuilderMesh.positions.CopyTo(localVertices, 0);

        // Track the current vertex offset
        int vertexOffset = vertices.Count;

        // Transform ProBuilder vertices to world space and add to the global list
        for (int i = 0; i < localVertices.Length; i++)
        {
            vertices.Add(proBuilderMesh.transform.TransformPoint(localVertices[i]));
        }

        // Add triangle indices, filtering for walkable faces
        foreach (var face in proBuilderMesh.faces)
        {
            // Convert the ReadOnlyCollection<int> to an array
            int[] indexes = new List<int>(face.indexes).ToArray();

            if (indexes.Length < 3) continue; // Skip degenerate faces

            // Get the first three vertices of the face
            Vector3 v0 = proBuilderMesh.transform.TransformPoint(localVertices[indexes[0]]);
            Vector3 v1 = proBuilderMesh.transform.TransformPoint(localVertices[indexes[1]]);
            Vector3 v2 = proBuilderMesh.transform.TransformPoint(localVertices[indexes[2]]);

            // Compute the face normal
            Vector3 edge1 = v1 - v0;
            Vector3 edge2 = v2 - v0;
            Vector3 faceNormal = Vector3.Cross(edge1, edge2).normalized;

            // Check if the face is walkable (floor-like)
            if (Vector3.Dot(faceNormal, Vector3.up) < 0.9f) // Adjust threshold as needed
            {
                continue; // Skip non-floor triangles
            }

            // Add triangle indices, adjusting for the vertex offset
            foreach (var index in indexes)
            {
                triangles.Add(index + vertexOffset);
            }
        }
    }





    public GraphNode FindClosestNode(Vector3 position)
    {
        float minDistance = float.MaxValue;
        GraphNode closestNode = null;

        // Iterate through all nodes in the graph
        foreach (var node in walkableGraph.nodes)
        {
            float distance = Vector3.Distance(position, node.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    void OnDrawGizmos()
    {
        if (walkableGraph == null || walkableGraph.nodes.Count == 0)
            return;

        // Draw nodes
        Gizmos.color = nodeColor;
        foreach (var node in walkableGraph.nodes)
        {
            Gizmos.DrawSphere(node.position, nodeRadius);
        }

        // Draw edges
        Gizmos.color = edgeColor;
        foreach (var node in walkableGraph.nodes)
        {
            foreach (var neighbor in node.neighbors)
            {
                Gizmos.DrawLine(node.position, neighbor.position);
            }
        }
    }

    void OnValidate()
    {
        GenerateGraph();
    }
}









