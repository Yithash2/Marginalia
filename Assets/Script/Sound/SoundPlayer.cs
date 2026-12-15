using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundPlayer : MonoBehaviour
{
    private Sound? _currentSoundPlaying;
    private float _counter;
    private AudioSource _source;
    private Sound _nextSoundPlaying;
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
                if (SoundManager.Instance.CanPlaySound(sound.priority, transform))
                {
                    var newSource = go.GetComponent<AudioSource>();
                    Play(newSource, sound, pitch);
                    SoundManager.Instance.DeleteSound(newSource);
                }

            }
        }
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
        
        if(!SoundManager.Instance.CanPlaySound(newSound.priority, transform))
            return;
        
        _nextSoundPlaying = newSound;
        if(!_wantsToChangeSound)
            StartCoroutine(WaitUntilSoundFinished(pitch));
    }

    private bool _wantsToChangeSound;
    private IEnumerator WaitUntilSoundFinished(float pitch)
    {
        _wantsToChangeSound = true;
        
        SoundManager.Instance.DeleteSound(_source);
        
        if(!_source.loop)
            yield return new WaitUntil(() => !_source.isPlaying);
        
        Play(_source, _nextSoundPlaying, pitch);
        _currentSoundPlaying = _nextSoundPlaying;
        
        _counter = 0;

        _wantsToChangeSound = false;
    }

    public void StopPlaying()
    {
        if(!_source)return;
        if(_currentSoundPlaying == null) return;
        
        _currentSoundPlaying = null;
        SoundManager.Instance.DeleteSound(_source, true);
    }

    private void Update()
    {
        if(_currentSoundPlaying == null)
            return;
        
        _counter += Time.deltaTime;
        if (_counter >= _source?.clip.length * _source?.pitch)
        {
            if (_currentSoundPlaying?.loops == true)
            {
                var snd = _currentSoundPlaying.Value;
                StopPlaying();
                _counter = 0;
                PlaySound(snd, _source.pitch);
            }
            else
            {
                StopPlaying();
                _counter = 0;
            }
            
        }
    }
    
    
}
