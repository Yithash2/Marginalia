using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance{
        get;
        protected set;
    }

    [SerializeField] private int maxNumberOfSoundPlaying;
    private PriorityQueue<AudioSource> _queue;

    [SerializeField] private float maxHearingDistance;

    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;

        _queue = new PriorityQueue<AudioSource>(s=>priority(s));
    }

    private float priority(AudioSource s)
    {
        return s.priority;
    }

    public bool PlaySound(AudioSource value)
    {
        if (_queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = _queue.HasLowerPriority(priority(value));
            if (i == -1)
            {
                return false;
            }
            _queue.ReplaceAt(i,value);
            return true;
            
        }
        _queue.Add(value);
        return true;
    }

    public void DeleteSound(AudioSource player)
    {
        _queue.Delete(player);
    }

    public bool CanPlaySound(float value)
    {
        if (_queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = _queue.HasLowerPriority(value);
            if (i == -1)
            {
                return false;
            }
        }

        return true;
    }


}
