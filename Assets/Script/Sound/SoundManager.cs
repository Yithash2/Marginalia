using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance{
        get;
        protected set;
    }

    [SerializeField] private int maxNumberOfSoundPlaying;
    private PriorityQueue<AudioSource> queue = new PriorityQueue<AudioSource>(s => s.priority);

    [SerializeField] private float maxHearingDistance;

    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
    }

    public bool PlaySound(AudioSource value)
    {
        if (queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = queue.HasLowerPriority(value);
            if (i == -1)
            {
                return false;
            }
            queue.ReplaceAt(i,value);
            return true;
            
        }
        queue.Add(value);
        return true;
    }

    public void DeleteSound(AudioSource player)
    {
        queue.Delete(player);
    }

    public bool CanPlaySound(AudioSource value)
    {
        if (queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = queue.HasLowerPriority(value);
            if (i == -1)
            {
                return false;
            }
        }

        return true;
    }


}
