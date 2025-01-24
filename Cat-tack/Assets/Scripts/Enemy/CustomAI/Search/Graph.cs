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
}
