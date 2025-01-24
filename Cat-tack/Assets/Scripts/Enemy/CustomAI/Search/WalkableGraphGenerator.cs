using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

        // Ensure the WalkableAreaFilter has valid walkable triangles
        var walkableTriangles = walkableAreaFilter.walkableTriangles;
        if (walkableTriangles == null || walkableTriangles.Count == 0)
        {
            Debug.LogError("No walkable triangles found!");
            return;
        }

        Dictionary<Vector3, GraphNode> nodeLookup = new Dictionary<Vector3, GraphNode>();

        // Get the vertices and process the filtered triangles
        Vector3[] vertices = walkableAreaFilter.meshFilter.sharedMesh.vertices;
        foreach (var triangle in walkableTriangles)
        {
            // Get the world-space positions of the triangle's vertices
            Vector3 v0 = walkableAreaFilter.meshFilter.transform.TransformPoint(vertices[triangle[0]]);
            Vector3 v1 = walkableAreaFilter.meshFilter.transform.TransformPoint(vertices[triangle[1]]);
            Vector3 v2 = walkableAreaFilter.meshFilter.transform.TransformPoint(vertices[triangle[2]]);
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
        if (walkableAreaFilter == null)
            return;

        GenerateGraph();
    }
}




