using System;
using System.Collections;
using System.Collections.Generic;

public class PriorityQueue<T> : IEnumerable<Pairing<T>>
{
    
    public PriorityQueue(Func<T, float> priority)
    {
        queue = new List<Pairing<T>>();
        _priority = priority;
    }
    
    private List<Pairing<T>> queue;
    private Func<T, float> _priority;

    public void Add(T value)
    {
        var pair = new Pairing<T>();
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
    
    public int HasLowerPriority(float priority)
    {
        for (int i = 0; i < queue.Count; i++)
        {
            if (queue[i].Value < priority)
            {
                return i;
            }
        }

        return -1;
    }

    public void ReplaceAt(int i, T value)
    {
        var pair = new Pairing<T>();
        pair.Obj = value;
        pair.Value = _priority(value);
        queue[i] = pair;
    }

    public void Delete(T value)
    {
        var pair = new Pairing<T>();
        pair.Obj = value;
        pair.Value = _priority(value);
        queue.Remove(pair);
    }


    public int Count => queue.Count;

    public IEnumerator<Pairing<T>> GetEnumerator()
    {
        return queue.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public struct Pairing<T>
{
    public T Obj;
    public float Value;

    public override bool Equals(object obj)
    {
        return Equals(obj is Pairing<T> ? (Pairing<T>)obj : default);
    }
        
    public bool Equals(Pairing<T> other)
    {
        return other.Obj.Equals(Obj);
    }

    public override int GetHashCode()
    {
        return Obj.GetHashCode();
    }
}