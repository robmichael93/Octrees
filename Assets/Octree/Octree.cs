using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Octree
{
    public OctreeNode rootNode;
    public List<OctreeNode> emptyLeaves = new List<OctreeNode>();
    public Graph navigationGraph;
   
    public Octree(GameObject[] worldObjects, float minNodeSize, Graph navGraph)
    {
        Bounds bounds = new Bounds();
        navigationGraph = navGraph;

        foreach(GameObject go in worldObjects)
        {
            bounds.Encapsulate(go.GetComponent<Collider>().bounds);
        }

        float maxSize = Mathf.Max(new float[]{bounds.size.x, bounds.size.y, bounds.size.z});
        Vector3 sizeVector = new Vector3(maxSize, maxSize, maxSize) * 1.0f;
        bounds.SetMinMax(bounds.center - sizeVector, bounds.center + sizeVector);

        rootNode = new OctreeNode(bounds, minNodeSize, null);
        AddObjects(worldObjects);
        GetEmptyLeaves(rootNode);
        ConnectLeafNodeNeighbors();
        // ProcessExtraConnections();
        // Debug.Log("Number of edges: " + navigationGraph.edges.Count);
    }

    public void AddObjects(GameObject[] worldObjects)
    {
        foreach (GameObject go in worldObjects)
        {
            rootNode.AddObject(go);
        }
    }

    public int FindBindingNode(OctreeNode node, Vector3 position)
    {
        int found = -1;
        if (node == null)
        {
            return -1;
        }
        if (node.children == null)
        {
            if (node.getContainedObjects().Count == 0 && node.getNodeBounds().Contains(position))
            {
                return node.id;
            }
        }
        else
        {
            for (int i = 0; i < 8; i++)
            {
                found = FindBindingNode(node.children[i], position);
                if (found >= 0)
                {
                    break;
                }
            }
        }
        return found;
    }

    public int AddDestination(Vector3 destination)
    {
        return FindBindingNode(rootNode, destination);
    }

    public void GetEmptyLeaves(OctreeNode node)
    {
        if (node == null)
        {
            return;
        }
        if (node.children == null)
        {
            if (node.getContainedObjects().Count == 0)
            {
                emptyLeaves.Add(node);
                navigationGraph.AddNode(node);
            }
        }
        else
        {
            for (int i = 0; i < 8; i++)
            {
                GetEmptyLeaves(node.children[i]);
                // for (int s = 0; s < 8; s++)
                // {
                //     if (s != i)
                //     {
                //         navigationGraph.AddEdge(node.children[i], node.children[s]);
                //     }
                // }
            }
        }
    }

    void ProcessExtraConnections()
    {
        Dictionary<int, int> subGraphConnections = new Dictionary<int, int>();
        foreach (OctreeNode i in emptyLeaves)
        {
            foreach (OctreeNode j in emptyLeaves)
            {
                if (i.id != j.id && i.getParent().id != j.getParent().id)
                {
                    RaycastHit hitInfo;
                    Vector3 direction = j.getNodeBounds().center - i.getNodeBounds().center;
                    float accuracy = 1.0f;
                    if (!Physics.SphereCast(i.getNodeBounds().center, accuracy, direction, out hitInfo))
                    {
                        if (subGraphConnections.TryAdd(i.getParent().id, j.getParent().id))
                        {
                            navigationGraph.AddEdge(i, j);
                        }
                    }
                }
            }
        }
    }

    void ConnectLeafNodeNeighbors()
    {
        List<Vector3> rays = new List<Vector3>()
        {
            new Vector3(1, 0, 0),
            new Vector3(-1, 0, 0),
            new Vector3(0, 1, 0),
            new Vector3(0, -1, 0),
            new Vector3(0, 0, 1),
            new Vector3(0, 0, -1)
        };
        for (int i = 0; i < emptyLeaves.Count; i++)
        {
            List<OctreeNode> neighbors = new List<OctreeNode>();
            for (int j = 0; j < emptyLeaves.Count; j++)
            {
                if (i != j)
                {
                    for (int r = 0; r < 6; r++)
                    {
                        Ray ray = new Ray(emptyLeaves[i].getNodeBounds().center, rays[r]);
                        float maxLength = emptyLeaves[i].getNodeBounds().size.x / 2.0f + 0.01f;
                        float hitLength;
                        if (emptyLeaves[j].getNodeBounds().IntersectRay(ray, out hitLength))
                        {
                            if (hitLength < maxLength)
                            {
                                neighbors.Add(emptyLeaves[j]);
                            }
                        }
                    }
                }
            }
            foreach (OctreeNode n in neighbors)
            {
                navigationGraph.AddEdge(emptyLeaves[i], n);
            }
        }
    }
}
