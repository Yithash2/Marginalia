using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundPlayer : MonoBehaviour
{
    private Sound? _currentSoundPlaying;
    private float _counter;
    private AudioSource _source;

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
        
        if ((bool)_currentSoundPlaying?.canBePlayedWithOtherSound)
        {
            var newSource = new AudioSource();
            if(SoundManager.Instance.CanPlaySound(_source))
                Play(newSource, sound);
            
            Destroy(_source, sound.clip.length);
        }
        else
        {
            if (_currentSoundPlaying?.priority < sound.priority)
            {
                ChangeSound(sound);
            }
        }
    }

    private void Play(AudioSource source, Sound newSound)
    {
        SoundManager.Instance.PlaySound(_source);
        _source.clip = newSound.clip;
        _source.maxDistance = newSound.distance;
        _source.priority = newSound.priority;
        _source.Play();
    }

    private void ChangeSound(Sound newSound)
    {
        
        if(!SoundManager.Instance.CanPlaySound(_source))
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

    private void StopPlaying()
    {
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
