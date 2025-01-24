using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GraphNode
{
    public Vector3 position; // World-space position of the node
    public List<GraphNode> neighbors; // Connected nodes
    public float gCost; // Cost from start node
    public float hCost; // Heuristic cost to end node
    public float fCost => gCost + hCost; // Total cost (g + h)
    public GraphNode parent; // For path reconstruction

    public GraphNode(Vector3 position)
    {
        this.position = position;
        neighbors = new List<GraphNode>();
    }
}
