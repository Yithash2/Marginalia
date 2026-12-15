using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance{
        get;
        protected set;
    }

    [SerializeField] private int maxNumberOfSoundPlaying;
    private PriorityQueue<AudioSource> _queue;

    [SerializeField] private float minDistanceBetweenSounds;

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

    public void PlaySound(AudioSource value)
    {
        if (!CanPlaySound(value)) return;
        
        if (_queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = _queue.HasLowerPriority(priority(value));
            if (i == -1)
            {
                return;
            }
            _queue.ReplaceAt(i,value);
        }
        _queue.Add(value);
    }

    public void DeleteSound(AudioSource player, bool interupt = false)
    {
        StartCoroutine(WaitBeforeRemoving(player, interupt));
    }

    private IEnumerator WaitBeforeRemoving(AudioSource player, bool interupt)
    {
        if (!interupt)
        {
            if (!player.loop)
                yield return new WaitUntil(() => !player.isPlaying);
        }
        player.Stop();
        yield return new WaitForSeconds(Random.Range(0f, 0.2f));
        _queue.Delete(player);
    }

    public bool CanPlaySound(AudioSource source)
    {
        float value = priority(source);
        
        if (_queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = _queue.HasLowerPriority(value);
            if (i == -1)
            {
                return false;
            }
        }
        
        foreach (var players in _queue)
        {
            if(players.Obj == source)
                continue;
            
            if (Vector2.Distance(players.Obj.transform.position, source.transform.position) < minDistanceBetweenSounds)
            {
                return false;
            }
        }

        return true;
    }
    
    public bool CanPlaySound(float value, Transform objTransform)
    {
        if (_queue.Count >= maxNumberOfSoundPlaying)
        {
            int i = _queue.HasLowerPriority(value);
            if (i == -1)
            {
                return false;
            }
        }
        
        foreach (var players in _queue)
        {
            if(objTransform == players.Obj.transform) 
                continue;
            
            if (Vector2.Distance(players.Obj.transform.position, objTransform.position) < minDistanceBetweenSounds)
            {
                return false;
            }
        }

        return true;
    }


}
