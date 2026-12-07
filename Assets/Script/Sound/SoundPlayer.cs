using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundPlayer : MonoBehaviour
{
    private Sound? _currentSoundPlaying;
    private float _counter;
    private AudioSource _source;
    [SerializeField] private GameObject sourcePrefab;

    private void OnValidate()
    {
        _source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _source = GetComponent<AudioSource>();
    }

    public void PlaySound(Sound sound, float pitch)
    {
        if (Random.Range(0, 1) > sound.chance)
            return;

        if (_currentSoundPlaying == null)
        {
            ChangeSound(sound, pitch);
        }
        else
        {
            if (_currentSoundPlaying?.priority <= sound.priority)
            {
                ChangeSound(sound, pitch);
            }
            else if(sound.canBePlayedWithOtherSound)
            {
                var go = Instantiate(sourcePrefab, transform.position, Quaternion.identity);
                if (SoundManager.Instance.CanPlaySound(sound.priority))
                {
                    var newSource = go.GetComponent<AudioSource>();
                    Play(newSource, sound, pitch);
                    StartCoroutine(DestroyIn(newSource, newSource.clip.length));
                }

            }
        }
    }

    private IEnumerator DestroyIn(AudioSource source, float t)
    {
        yield return new WaitForSeconds(t);
        Destroy(source.gameObject);
    }

    private void Play(AudioSource source, Sound newSound, float pitch)
    {
        SoundManager.Instance.PlaySound(source);
        source.pitch = pitch;
        source.clip = newSound.clip;
        source.loop = newSound.loops;
        source.maxDistance = newSound.distance;
        source.priority = newSound.priority;
        source.volume = newSound.volume;
        source.Play();
    }

    private void ChangeSound(Sound newSound, float pitch)
    {
        
        if(!SoundManager.Instance.CanPlaySound(_source.priority))
            return;

        StartCoroutine(WaitUntilSoundFinished(newSound, pitch));
    }

    private IEnumerator WaitUntilSoundFinished(Sound newSound, float pitch)
    {
        yield return new WaitUntil(() => !_source.isPlaying);
        
        Play(_source, newSound, pitch);
        _currentSoundPlaying = newSound;
        
        if (!newSound.loops)
            _counter = 0;
        else _counter = -1;
    }

    public void StopPlaying()
    {
        if(!_source)return;
        if(_currentSoundPlaying == null) return;
        
        _source.Stop();
        _currentSoundPlaying = null;
        SoundManager.Instance.DeleteSound(_source);
    }

    private void Update()
    {
        if(_currentSoundPlaying == null)
            return;
        
        if (_currentSoundPlaying?.loops == true)
            return;
        
        _counter += Time.deltaTime;
        if (_counter >= _currentSoundPlaying?.clip.length)
        {
            StopPlaying();
            _counter = 0;
        }
    }
    
    
}
