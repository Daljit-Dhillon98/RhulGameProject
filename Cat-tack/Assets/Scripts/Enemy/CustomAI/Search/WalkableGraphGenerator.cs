using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkableGraphGenerator : MonoBehaviour
{
    public MeshFilter meshFilter; // The walkable area's mesh
    public WalkableAreaFilter walkableAreaFilter; // Reference to your walkable area filter
    public Graph walkableGraph = new Graph();

    void GenerateGraph()
    {
        walkableGraph.nodes.Clear();

        // Get the walkable triangles
        var walkableTriangles = walkableAreaFilter.walkableTriangles;
        if (walkableTriangles == null || walkableTriangles.Count == 0)
        {
            Debug.LogError("No walkable triangles found!");
            return;
        }

        // Map triangle centroids to nodes
        Dictionary<Vector3, GraphNode> nodeLookup = new Dictionary<Vector3, GraphNode>();

        foreach (var triangle in walkableTriangles)
        {
            Vector3[] vertices = meshFilter.sharedMesh.vertices;

            // Get the world-space positions of the triangle's vertices
            Vector3 v0 = meshFilter.transform.TransformPoint(vertices[triangle[0]]);
            Vector3 v1 = meshFilter.transform.TransformPoint(vertices[triangle[1]]);
            Vector3 v2 = meshFilter.transform.TransformPoint(vertices[triangle[2]]);

            // Calculate the centroid of the triangle
            Vector3 centroid = (v0 + v1 + v2) / 3f;

            // Create or reuse a node for the centroid
            if (!nodeLookup.TryGetValue(centroid, out GraphNode node))
            {
                node = new GraphNode(centroid);
                nodeLookup[centroid] = node;
                walkableGraph.AddNode(node);
            }

            // Connect the centroid to its vertices (shared vertices = adjacency)
            foreach (var vertex in new[] { v0, v1, v2 })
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

        Debug.Log($"Generated walkable graph with {walkableGraph.nodes.Count} nodes.");
    }
}

