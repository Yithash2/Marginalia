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

    public void PlaySound(Sound sound)
    {
        if (Random.Range(0, 1) > sound.chance)
            return;

        if (_currentSoundPlaying == null)
        {
            ChangeSound(sound);
            return;
        }

        if (_currentSoundPlaying?.priority <= sound.priority)
        {
            ChangeSound(sound);
        }
        else if( (bool)_currentSoundPlaying?.canBePlayedWithOtherSound)
        {
            var go = Instantiate(sourcePrefab, transform.position, Quaternion.identity);
            if (SoundManager.Instance.CanPlaySound(sound.priority))
            {
                var newSource = go.GetComponent<AudioSource>();
                Play(newSource, sound);
                StartCoroutine(DestroyIn(newSource, newSource.clip.length));
            }

        }
        
    }

    private IEnumerator DestroyIn(AudioSource source, float t)
    {
        yield return new WaitForSeconds(t);
        Destroy(source.gameObject);
    }

    private void Play(AudioSource source, Sound newSound)
    {
        SoundManager.Instance.PlaySound(source);
        source.clip = newSound.clip;
        source.loop = newSound.loops;
        source.maxDistance = newSound.distance;
        source.priority = newSound.priority;
        source.volume = newSound.volume;
        source.Play();
    }

    private void ChangeSound(Sound newSound)
    {
        
        if(!SoundManager.Instance.CanPlaySound(_source.priority))
            return;
            
        if (_source.isPlaying)
        {
            StopPlaying();
        }

        Play(_source, newSound);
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
        
        if ((bool)_currentSoundPlaying?.loops)
            return;
        
        _counter += Time.deltaTime;
        if (_counter >= _currentSoundPlaying?.clip.length)
        {
            StopPlaying();
            _counter = 0;
        }
    }
    
    
}
