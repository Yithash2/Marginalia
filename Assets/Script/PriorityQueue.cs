using System;
using System.Collections.Generic;

public class PriorityQueue<T>
{
    
    public PriorityQueue(Func<T, float> priority)
    {
        queue = new List<Pairing>();
        _priority = priority;
    }
    
    struct Pairing
    {
        public T Obj;
        public float Value;
    }
    
    private List<Pairing> queue;
    private Func<T, float> _priority;

    public void Add(T value)
    {
        var pair = new Pairing();
        pair.Obj = value;
        pair.Value = _priority(value);
        
        for (int i = 0; i < queue.Count; i++)
        {
            if (queue[i].Value < pair.Value)
            {
                queue.Insert(i, pair);
                return;
            }
        }
        queue.Add(pair);
    }

    
    public T Pop()
    {
        var result = queue[0].Obj;
        queue.RemoveAt(0);

        return result;
    }

    public T Peek()
    {
        return queue[0].Obj;
    }


    public int Count => queue.Count;

}
