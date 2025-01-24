using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder
{
    public static List<GraphNode> FindPath(GraphNode startNode, GraphNode goalNode)
    {
        HashSet<GraphNode> openSet = new HashSet<GraphNode> { startNode };
        HashSet<GraphNode> closedSet = new HashSet<GraphNode>();

        startNode.gCost = 0;
        startNode.hCost = Vector3.Distance(startNode.position, goalNode.position);

        while (openSet.Count > 0)
        {
            // Get the node with the lowest fCost
            GraphNode currentNode = null;
            foreach (var node in openSet)
            {
                if (currentNode == null || node.fCost < currentNode.fCost)
                    currentNode = node;
            }

            // If we reached the goal, reconstruct the path
            if (currentNode == goalNode)
                return ReconstructPath(goalNode);

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            foreach (var neighbor in currentNode.neighbors)
            {
                if (closedSet.Contains(neighbor))
                    continue;

                float tentativeGCost = currentNode.gCost + Vector3.Distance(currentNode.position, neighbor.position);
                if (!openSet.Contains(neighbor) || tentativeGCost < neighbor.gCost)
                {
                    neighbor.gCost = tentativeGCost;
                    neighbor.hCost = Vector3.Distance(neighbor.position, goalNode.position);
                    neighbor.parent = currentNode;

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return null; // No path found
    }

    private static List<GraphNode> ReconstructPath(GraphNode goalNode)
    {
        List<GraphNode> path = new List<GraphNode>();
        GraphNode currentNode = goalNode;

        while (currentNode != null)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        return path;
    }
}

