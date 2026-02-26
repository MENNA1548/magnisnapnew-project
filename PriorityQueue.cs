using System;
using System.Collections.Generic;

namespace intelligent_scissors
{
    
    public class PriorityQueue<T> where T : IComparable<T>
    {
        private List<T> data;

        public PriorityQueue()
        {
            this.data = new List<T>();
        }

        public void Enqueue(T item)
        {
            data.Add(item);
            int childindex = data.Count - 1;
            while (childindex > 0)
            {
                int parentindex = (childindex - 1) / 2;// a function that calculates the parent index
                if (data[childindex].CompareTo(data[parentindex]) >= 0) break;
                T tmp = data[childindex];
                data[childindex] = data[parentindex]; 
                data[parentindex] = tmp;
                childindex = parentindex;
            }
        }

        public T Dequeue()
        {
            if (data.Count == 0) return default(T); //works like a base case if there is nothing in the priority queue

            int lastindex = data.Count - 1;
            T frontItem = data[0];
            data[0] = data[lastindex];
            data.RemoveAt(lastindex);

            --lastindex;
            int pi = 0;
            while (true)
            {
                int ci = pi * 2 + 1;
                if (ci > lastindex) break;
                int rc = ci + 1;
                if (rc <= lastindex && data[rc].CompareTo(data[ci]) < 0) ci = rc;
                if (data[pi].CompareTo(data[ci]) <= 0) break;
                T tmp = data[pi]; data[pi] = data[ci]; data[ci] = tmp;
                pi = ci;
            }
            return frontItem;
        }

        public int Count()
        {
            return data.Count;
        }
    }
}