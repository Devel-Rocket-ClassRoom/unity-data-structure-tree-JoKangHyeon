
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PriorityQueueTest : MonoBehaviour
{
    private void Start()
    {
        PriorityQueue<int,int> queue = new PriorityQueue<int,int>();
        queue.Enqueue(3, 3);
        queue.Enqueue(1, 1);
        queue.Enqueue(8, 8);
        queue.Enqueue(4, 4);
        queue.Enqueue(7, 7);
        queue.Enqueue(10, 10);
        queue.Enqueue(2, 2);
        queue.Enqueue(6, 6);
        queue.Enqueue(9, 9);
        queue.Enqueue(5, 5);

        Debug.Log(queue.Count);
        while(queue.Count > 0)
        {
            Debug.Log(queue.Dequeue());
        }
    }
}

public class PriorityQueue<TElement, TPriority>
{
    private List<(TElement element, TPriority priority)> heap = new();

    IComparer<TPriority> comparer;

    public PriorityQueue()
    {
        heap = new();
        comparer = Comparer<TPriority>.Default;
    }

    public PriorityQueue(Comparer<TPriority> comparer)
    {
        heap = new();
        this.comparer = comparer;
    }

    public int Count { get => heap.Count; }

    public void Enqueue(TElement element, TPriority priority)
    {
        int currentPosition = Count;
        heap.Add((element, priority));

        while (currentPosition > 0)
        {
            int parentPosition = (currentPosition - 1) / 2;

            int compare = comparer.Compare(priority, heap[parentPosition].priority);
            if (compare < 0)
            {
                var temp = heap[parentPosition];
                heap[parentPosition] = heap[currentPosition];
                heap[currentPosition] = temp;

                currentPosition = parentPosition;
            }
            else
            {
                break;
            }
        }
    }

    public TElement Dequeue()
    {

        var returnValue = heap[0];

        heap[0] = heap[Count - 1];
        heap.RemoveAt(Count - 1);

        int currentPosition = 0;

        while (true)
        {
            int childPositionL = currentPosition * 2 + 1;
            int childPositionR = currentPosition * 2 + 2;
            int childCompareL = -1;
            int childCompareR = -1;

            if (childPositionL < Count)
            {
                childCompareL = comparer.Compare(heap[currentPosition].priority, heap[childPositionL].priority);
            }

            if (childPositionR < Count)
            {
                childCompareR = comparer.Compare(heap[currentPosition].priority, heap[childPositionR].priority);
            }

            if (childCompareL > 0 || childCompareR > 0)
            {
                int changeTarget = 0;
                if (childCompareL > 0 && childCompareR > 0)
                {
                    int lrCompare = comparer.Compare(heap[childPositionL].priority, heap[childPositionR].priority);

                    changeTarget = lrCompare < 0 ? childPositionL : childPositionR;
                }
                else if (childCompareL > 0)
                {
                    changeTarget = childPositionL;
                }
                else if (childCompareR > 0)
                {
                    changeTarget = childPositionR;
                }

                var temp = heap[changeTarget];
                heap[changeTarget] = heap[currentPosition];
                heap[currentPosition] = temp;

                currentPosition = changeTarget;
            }
            else
            {
                break;
            }
        }

        return returnValue.element;
    }

    public TElement Peek()
    {
        return heap[0].element;
    }

    public void Clear()
    {
        heap.Clear();
    }
}