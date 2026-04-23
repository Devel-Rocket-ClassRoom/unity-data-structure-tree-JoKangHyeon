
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
    private List<(TElement element, TPriority priority)> queue = new();

    public int Count { get => queue.Count; }

    public void Enqueue(TElement element, TPriority priority)
    {
        int currentPosition = Count;
        Comparer<TPriority> comparer = Comparer<TPriority>.Default;
        queue.Add((element, priority));

        while (currentPosition > 0)
        {
            int parentPosition = (currentPosition - 1) / 2;

            int compare = comparer.Compare(priority, queue[parentPosition].priority);
            if (compare < 0)
            {
                var temp = queue[parentPosition];
                queue[parentPosition] = queue[currentPosition];
                queue[currentPosition] = temp;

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
        var returnValue = queue[0];

        queue[0] = queue[Count - 1];
        queue.RemoveAt(Count - 1);

        Comparer<TPriority> comparer = Comparer<TPriority>.Default;
        int currentPosition = 0;

        while (true)
        {
            int childPositionL = currentPosition * 2 + 1;
            int childPositionR = currentPosition * 2 + 2;
            int childCompareL = -1;
            int childCompareR = -1;

            if (childPositionL < Count)
            {
                childCompareL = comparer.Compare(queue[currentPosition].priority, queue[childPositionL].priority);
            }

            if (childPositionR < Count)
            {
                childCompareR = comparer.Compare(queue[currentPosition].priority, queue[childPositionR].priority);
            }

            if (childCompareL > 0 || childCompareR > 0)
            {
                int changeTarget = 0;
                if (childCompareL > 0 && childCompareR > 0)
                {
                    int lrCompare = comparer.Compare(queue[childPositionL].priority, queue[childPositionR].priority);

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

                var temp = queue[changeTarget];
                queue[changeTarget] = queue[currentPosition];
                queue[currentPosition] = temp;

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
        return queue[0].element;
    }

    public void Clear()
    {
        queue.Clear();
    }
}