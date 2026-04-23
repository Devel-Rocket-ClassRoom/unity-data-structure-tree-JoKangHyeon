using NUnit.Framework.Constraints;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class TreeViewer : MonoBehaviour
{
    public enum Mode
    {
        Pow,
        LevelOrder,
        InOrder
    }

    public Mode mode = Mode.Pow;
    public GameObject nodePrefab;
    public float horizontalSpacing = 0.5f;
    public float verticalSpacing = 1f;

    Dictionary<TreeNode<int, string>, Vector3> nodePositions;
    Dictionary<TreeNode<int, string>, GameObject> nodeGameObjects;

    void Start()
    {
        var bst = new BinarySearchTree<int, string>();

        bst[8] = "ABC";
        bst[4] = "DEF";
        bst[12] = "GHI";
        bst[2] = "JKL";
        bst[6] = "MNO";
        bst[10] = "MNO";
        bst[14] = "MNO";
        bst[1] = "MNO";
        bst[3] = "MNO";
        bst[5] = "MNO";
        bst[7] = "MNO";
        bst[9] = "MNO";



        Show(bst.Root,bst.MaxHeight,Vector3.zero);
    }

    // Update is called once per frame
    void Update()
    {

    }

    static int inOrderPosX = 0;
    private void AssignPositionsInOrder(TreeNode<int, string> node, Vector3 position)
    {
        if(node.Left!=null)
            AssignPositionsInOrder(node.Left, position);

        nodePositions[node] = position + new Vector3(inOrderPosX * horizontalSpacing, node.Height * verticalSpacing, 0f);
        inOrderPosX++;

        if (node.Right!=null)
            AssignPositionsInOrder(node.Right, position);
    }


    private void AssignPositionsPow(
        TreeNode<int, string> node,
        Vector3 position)
    {
        if (node == null) return;

        nodePositions[node] = position;

        float offset = horizontalSpacing * 0.5f * Mathf.Pow(2, node.Height);

        Vector3 childBase = position + Vector3.down * verticalSpacing;

        AssignPositionsPow(node.Left, childBase + Vector3.left * offset);
        AssignPositionsPow(node.Right, childBase + Vector3.right * offset);
    }

    private void AssignPostionLevel(TreeNode<int, string> root, Vector3 position)
    {
        if (root == null) return;

        Queue<TreeNode<int, string>> queue = new();
        queue.Enqueue(root);

        int sameLevelCount = 0;
        int currentLevel = 0;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == null) continue;

            if(current.Left != null) queue.Enqueue(current.Left);
            if(current.Right != null) queue.Enqueue(current.Right);

            if(current.Height!=currentLevel)
            {
                currentLevel = current.Height;
                sameLevelCount = 0;
            }
            else
            {
                sameLevelCount++;
            }

            nodePositions[current] = position + new Vector3(sameLevelCount * horizontalSpacing, currentLevel * verticalSpacing, 0f);
        }
    }

    public void Show(TreeNode<int,string> root,int height, Vector3 position)
    {
        if(nodeGameObjects!= null)
        {
            foreach (var go in nodeGameObjects.Values)
            {
                Destroy(go);
            }
        }

        nodePositions = new();
        nodeGameObjects = new();

        switch(mode)
        {
            case Mode.Pow:
                AssignPositionsPow(root, position);
                break;
            case Mode.LevelOrder:
                AssignPostionLevel(root, position);
                break;
            case Mode.InOrder:
                inOrderPosX = 0;
                AssignPositionsInOrder(root, position);
                break;
        }

        foreach (var kvp in nodePositions)
        {
            var node = kvp.Key;
            var pos = kvp.Value;

            var go = Instantiate(nodePrefab, pos, Quaternion.identity, transform);
            go.name = $"Node {node.Key}: {node.Value}";
            nodeGameObjects[node] = go;

            TextMeshPro text = go.transform.GetChild(1).GetComponent<TextMeshPro>();
            text.text = node.Value;

            if (node == root)
            {
                nodeGameObjects[node].transform.GetChild(0).gameObject.SetActive(false);
            }
        }

        foreach (var kvp in nodePositions)
        {
            var node = kvp.Key;
            var pos = kvp.Value;
            if (node.Left != null)
            {
                var leftPos = nodePositions[node.Left];
                LineRenderer lineRenderer = nodeGameObjects[node.Left].transform.GetChild(0).GetComponent<LineRenderer>();
                lineRenderer.SetPosition(0, pos);
                lineRenderer.SetPosition(1, leftPos);
            }
            if (node.Right != null)
            {
                var rightPos = nodePositions[node.Right];
                LineRenderer lineRenderer = nodeGameObjects[node.Right].transform.GetChild(0).GetComponent<LineRenderer>();
                lineRenderer.SetPosition(0, pos);
                lineRenderer.SetPosition(1, rightPos);
            }
        }
    }
}


