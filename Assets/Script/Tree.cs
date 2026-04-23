using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TreeEditor;
using UnityEditor.Build;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class TreeNode<Tkey, TValue>
{
    public Tkey Key { get; set; }
    public TValue Value { get; set; }
    public int Height { get; set; }

    public TreeNode<Tkey, TValue> Left { get; set; }
    public TreeNode<Tkey, TValue> Right { get; set; }

    public TreeNode(Tkey key, TValue value)
    {
        Key = key;
        Value = value;
        Height = 1;
    }
}

public class BinarySearchTree<TKey, TValue> : IDictionary<TKey, TValue> where TKey : IComparable<TKey>
{
    protected TreeNode<TKey, TValue> root;
    public int MaxHeight = 0;

    public TreeNode<TKey, TValue> Root => root;

    public BinarySearchTree()
    {
        root = null;
    }
    public TValue this[TKey key]
    {
        get
        {
            if (TryGetValue(key, out TValue value))
            {
                return value;
            }
            else
            {
                throw new KeyNotFoundException($"키 {key} 없음!");
            }

        }
        set => root = AddOrUpdate(root, key, value);
    }

    public ICollection<TKey> Keys => InOrederTraversal().Select(kvp => kvp.Key).ToList();

    public ICollection<TValue> Values => InOrederTraversal().Select(kvp => kvp.Value).ToList();

    public int Count => CountNodes(root);

    protected virtual int CountNodes(TreeNode<TKey, TValue> node)
    {
        if (node == null)
        {
            return 0;
        }
        return 1 + CountNodes(node.Left) + CountNodes(node.Right);
    }

    public bool IsReadOnly => false;

    public void Add(TKey key, TValue value)
    {
        root = Add(root, key, value);
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    protected virtual TreeNode<TKey, TValue> Add(TreeNode<TKey, TValue> node, TKey key, TValue value)
    {
        if (node == null)
        {
            return new TreeNode<TKey, TValue>(key, value);
        }

        int compare = key.CompareTo(node.Key);
        if (compare < 0)
        {
            node.Left = Add(node.Left, key, value);
        }
        else if (compare > 0)
        {
            node.Right = Add(node.Right, key, value);
        }
        else
        {
            throw new ArgumentException($"키 {node.Key} 가 존재합니다.");
        }
        UpdateHeight(node);
        return node;
    }

    protected virtual TreeNode<TKey, TValue> AddOrUpdate(TreeNode<TKey, TValue> node, TKey key, TValue value)
    {
        if (node == null)
        {
            return new TreeNode<TKey, TValue>(key, value);
        }

        int compare = key.CompareTo(node.Key);
        if (compare < 0)
        {
            node.Left = AddOrUpdate(node.Left, key, value);
        }
        else if (compare > 0)
        {
            node.Right = AddOrUpdate(node.Right, key, value);
        }
        else
        {
            node.Value = value;
        }
        UpdateHeight(node);
        return node;
    }

    public void Clear()
    {
        root = null;
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        return TryGetValue(item.Key, out _);
    }

    public bool ContainsKey(TKey key)
    {
        return TryGetValue(key, out _);
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        foreach (var item in this)
        {
            array[arrayIndex++] = item;
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return InOrederTraversal().GetEnumerator();
    }
    public virtual IEnumerable<KeyValuePair<TKey, TValue>> InOrederTraversal()
    {
        return InOrederTraversal(root);
    }
    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> InOrederTraversal(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {
            foreach (var kvp in InOrederTraversal(node.Left))
            {
                yield return kvp;
            }

            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value);
            foreach (var kvp in InOrederTraversal(node.Right))
            {
                yield return kvp;
            }

        }
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> PreOrederTraversal()
    {
        return PreOrederTraversal(root);
    }
    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> PreOrederTraversal(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {
            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value);

            foreach (var kvp in PreOrederTraversal(node.Left))
            {
                yield return kvp;
            }

            foreach (var kvp in PreOrederTraversal(node.Right))
            {
                yield return kvp;
            }

        }
    }

    public virtual IEnumerable<TreeNode<TKey, TValue>> PostOrederTraversal()
    {
        return PostOrederTraversal(root);
    }
    protected virtual IEnumerable<TreeNode<TKey, TValue>> PostOrederTraversal(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {

            foreach (var kvp in PostOrederTraversal(node.Left))
            {
                yield return kvp;
            }

            foreach (var kvp in PostOrederTraversal(node.Right))
            {
                yield return kvp;
            }

            yield return node;
        }
    }


    public bool Remove(TKey key)
    {
        int initialCount = Count;
        root = Remove(root, key);
        return Count < initialCount;
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        return Remove(item.Key);
    }

    protected virtual TreeNode<TKey, TValue> Remove(TreeNode<TKey, TValue> node, TKey key)
    {
        if (node == null)
        {
            return node;
        }
        int compare = key.CompareTo(node.Key);
        if (compare < 0)
        {
            node.Left = Remove(node.Left, key);
        }
        else if (compare > 0)
        {
            node.Right = Remove(node.Right, key);
        }
        else
        {
            if (node.Left == null)
            {
                return node.Right;
            }
            else if (node.Right == null)
            {
                return node.Left;
            }
            TreeNode<TKey, TValue> minNode = FindMin(node.Right);

            node.Key = minNode.Key;
            node.Value = minNode.Value;

            node.Right = Remove(node.Right, minNode.Key);
        }
        UpdateHeight(node);
        return node;
    }

    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> LevelOrderTraversal()
    {
        return LevelOrderTraversal(root);
    }

    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> LevelOrderTraversal(TreeNode<TKey, TValue> node)
    {
        if (node == null)
        {
            yield break;
        }
        Queue<TreeNode<TKey, TValue>> queue = new();

        queue.Enqueue(node);

        while (queue.Count > 0)
        {
            TreeNode<TKey, TValue> current = queue.Dequeue();

            yield return new KeyValuePair<TKey, TValue>(current.Key, current.Value);

            if (current.Left != null)
            {
                queue.Enqueue(current.Left);
            }
            if (current.Right != null)
            {
                queue.Enqueue(current.Right);
            }
        }
    }

    protected virtual TreeNode<TKey, TValue> FindMin(TreeNode<TKey, TValue> node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        return TryGetValue(root, key, out value);
    }
    protected bool TryGetValue(TreeNode<TKey, TValue> node, TKey key, out TValue value)
    {
        if (node == null)
        {
            value = default;
            return false;
        }
        int compare = key.CompareTo(node.Key);
        if (compare == 0)
        {
            value = node.Value;
            return true;
        }
        else if (compare < 0)
        {
            return TryGetValue(node.Left, key, out value);
        }
        else
        {
            return TryGetValue(node.Right, key, out value);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    protected virtual void UpdateHeight(TreeNode<TKey, TValue> node)
    {
        node.Height = Mathf.Max(Height(node.Left), Height(node.Right)) + 1;
        MaxHeight = Mathf.Max(MaxHeight, node.Height);
    }
    protected virtual int Height(TreeNode<TKey, TValue> node)
    {
        return node == null ? 0 : node.Height;
    }
}

public class AVLTree<TKey,TValue> : BinarySearchTree<TKey,TValue> where TKey : IComparable<TKey>
{
    public AVLTree() : base()
    {

    }

    protected int BalanceFactor(TreeNode<TKey,TValue> node)
    {
        return node == null?0:Height(node.Left)-Height(node.Right);
    }

    protected TreeNode<TKey, TValue> RotateRight(TreeNode<TKey, TValue> node)
    {
        var leftChild = node.Left;
        var rightSubtreeOfLeftChild = node.Left.Right;

        //var leftSubtreeOfRightChild = node.Left.Left;

        leftChild.Right = node;
        node.Left = rightSubtreeOfLeftChild;

        UpdateHeight(node);
        UpdateHeight(leftChild);
        return leftChild;
    }

    protected TreeNode<TKey, TValue> RotateLeft(TreeNode<TKey, TValue> node)
    {
        var rightChild = node.Right;
        var leftSubtreeOfRightChild = node.Right.Left;

        //var leftSubtreeOfRightChild = node.Left.Left;

        rightChild.Left = node;
        node.Right = leftSubtreeOfRightChild;

        UpdateHeight(node);
        UpdateHeight(rightChild);
        return rightChild;
    }

    protected TreeNode<TKey,TValue> Balance(TreeNode<TKey,TValue> node)
    {
        int bf = BalanceFactor(node);

        if (bf > 1)
        {
            //LR
            if (BalanceFactor(node.Left) < 0)
            {
                node.Left = RotateLeft(node.Left);
            }

            //LL
            return RotateRight(node);
        }
        else if(bf<-1)
        {
            //RL
            if (BalanceFactor(node.Right) > 0)
            {
                node.Right = RotateRight(node.Right);
            }

            //RR
            return RotateLeft(node);
        }

        return node;
    }

    protected override TreeNode<TKey, TValue> Add(TreeNode<TKey, TValue> node, TKey key, TValue value)
    {
        node = base.Add(node, key, value); ;
        Balance(node);
        return node;
    }

    protected override TreeNode<TKey, TValue> AddOrUpdate(TreeNode<TKey, TValue> node, TKey key, TValue value)
    {
        node = base.AddOrUpdate(node, key, value);
        Balance(node);
        return node;
    }

    protected override TreeNode<TKey, TValue> Remove(TreeNode<TKey, TValue> node, TKey key)
    {
        node = base.Remove(node, key);
        if (node == null) { return null; }
        Balance(node);
        return node;
    }

    public bool IsBalanced()
    {
        return IsBalanced(root);
    }

    public bool IsBalanced(TreeNode<TKey, TValue> node)
    {
        if(node == null)
        {
            return true;
        }

        int bf = BalanceFactor(node);
        if (Mathf.Abs(bf) > 1)
        {
            return false;
        }

        return IsBalanced(node.Left) && IsBalanced(node.Right);
    }
}