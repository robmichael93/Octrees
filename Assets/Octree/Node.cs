using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Node
{
    [SerializeReference] public List<Edge> edgeList = new List<Edge>();
    [SerializeReference] public Node path = null;
    public OctreeNode octreeNode;
    public float f, g, h;
    [SerializeReference] public Node cameFrom;
    
    public Node(OctreeNode n)
    {
        octreeNode = n;
        path = null;
    }

    public OctreeNode getNode()
    {
        return octreeNode;
    }
}
