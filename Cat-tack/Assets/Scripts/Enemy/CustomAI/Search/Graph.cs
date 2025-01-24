using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graph
{
    public List<GraphNode> nodes = new List<GraphNode>();

    // Add a node to the graph
    public void AddNode(GraphNode node)
    {
        nodes.Add(node);
    }

    // Connect two nodes (bidirectional by default)
    public void ConnectNodes(GraphNode nodeA, GraphNode nodeB, bool bidirectional = true)
    {
        if (!nodeA.neighbors.Contains(nodeB))
            nodeA.neighbors.Add(nodeB);

        if (bidirectional && !nodeB.neighbors.Contains(nodeA))
            nodeB.neighbors.Add(nodeA);
    }

    // Find the closest node to a given position
    public GraphNode FindClosestNode(Vector3 position)
    {
        GraphNode closestNode = null;
        float minDistance = float.MaxValue;

        foreach (var node in nodes)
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
}
