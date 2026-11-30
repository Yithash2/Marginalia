using System;
using System.Collections;
using Script.Banks;
using UnityEngine;
using Random = UnityEngine.Random;

public class Drollery : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    
    public DrollerySpecies specie;
    public DrollerySounds sound;

    public DrolleryJob.JobType currentJob;
    
    [ReadOnly, NoName] public DrolleryJob job;
    
    public enum DrolleryState
    {
        Waiting, Travelling, Erring, Ready
    }

    private Vector3 _targetPlace;

    [ReadOnly] public DrolleryState currentState = DrolleryState.Ready;
    [ReadOnly] public bool isTired;
    [ReadOnly] public bool isSleeping;
    private bool _tryingToSleep;

    private bool _isDying;

    [ReadOnly] public float currentEnergy;
    
    [ReadOnly] public int currentLifetime;

    private void OnValidate()
    {
        job = DrolleryJob.Jobs[currentJob];
    }

    private void OnEnable()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Spawn();
        currentState = DrolleryState.Ready;
    }

    public void FixedUpdate()
    {
        if (isSleeping) return;
        
        if (isTired)
        {
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerSecondTired *
                                                  Time.fixedDeltaTime);
            
            print("AAAAAAAAAAAAa");
            if(!_tryingToSleep)
                TryToGoSleep();
        }
        
        switch (currentState)
        {
            case DrolleryState.Travelling :
                Travel();
                break;
            case DrolleryState.Ready :
                if (isTired){
                    var rdmH = Random.Range(0.2f, 0.8f);
                    var rdmV = Random.Range(0.2f, 0.8f);

                    var pos = Camera.main.ViewportToWorldPoint(new Vector3(rdmH, rdmV));
                    pos.z = 0;
                    var direction = (pos - transform.position).normalized;
                    _targetPlace = direction + transform.position;
                    currentState = DrolleryState.Erring;
                }else if (currentJob == DrolleryJob.JobType.None){
                    var rdmH = Random.Range(0.2f, 0.8f);
                    var rdmV = Random.Range(0.2f, 0.8f);

                    var pos = Camera.main.ViewportToWorldPoint(new Vector3(rdmH, rdmV));
                    pos.z = 0;
                    var direction = (pos - transform.position).normalized;
                    _targetPlace = direction + transform.position;
                    currentState = DrolleryState.Erring;
                }
                else{
                    Working();
                }
                break;
            case DrolleryState.Erring : 
                Erring();
                break;
            
        }

        if (currentEnergy <= 0)
        {
            currentEnergy = 0;
            isTired = true;
        }
        
    }

    private void Travel()
    {
        transform.position = Vector3.Slerp(transform.position, _targetPlace, 0.125f);

        if (Vector2.Distance(transform.position, _targetPlace) < 1f)
        {
            currentState = DrolleryState.Waiting;
        }
    }

    private void TravelToWonder()
    {
        transform.position = Vector3.Lerp(transform.position, _targetPlace, 0.125f);
    }

    private void Erring()
    {
        if (Vector2.Distance(transform.position, _targetPlace) < 0.3f)
        {
            var rdmH = Random.Range(0.2f, 0.8f);
            var rdmV = Random.Range(0.2f, 0.8f);

            var pos = Camera.main.ViewportToWorldPoint(new Vector3(rdmH, rdmV));
            pos.z = 0;
            var direction = (pos - transform.position).normalized * 2;
            _targetPlace = direction + transform.position;
        }   
        TravelToWonder();
    }

    public void Working()
    {
        
    }

    public void TryToGoSleep()
    {
        Building appartCity =
            GameManager.Instance.TryFindClosestBuilding(transform.position, Building.BuildingType.Sleep);

        if (appartCity)
        {
            _tryingToSleep = true;
            appartCity.PlacesDisponible++;
            StartCoroutine(SleepCoroutine(appartCity));
        }
    }

    private IEnumerator SleepCoroutine(Building appartCity)
    {
        currentState = DrolleryState.Travelling;
        _targetPlace = appartCity.transform.position;
        
        while (currentState != DrolleryState.Waiting)
        {
            if (_isDying)
            {
                appartCity.PlacesDisponible--;
                yield break;
            }
            
            if (!appartCity.CanGetIn())
            {
                currentState = DrolleryState.Ready;
                _tryingToSleep = false;
                yield break;
            }
            
            yield return 0;
        }
        
        
        isSleeping = true;

        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=1)
        {
            if (_isDying)
            {
                appartCity.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }
        
        _spriteRenderer.enabled = false;
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeSleeping; t+=1)
        {
            if (_isDying)
            {
                appartCity.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }

        _spriteRenderer.enabled = true;
        isSleeping = false;
        currentEnergy = GameManager.Instance.GlobalStatistics.amountOfEnergyPerDay;
        isTired = false;
        appartCity.PlacesDisponible--;
        currentState = DrolleryState.Ready;
        _tryingToSleep = false;

    }

    public void Spawn()
    {
        GameManager.Instance.AddDrollery(this);
        name = GameManager.Instance.TheAmazingDrolleryBank.GetRandomName();
        specie = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSpecie();
        sound = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSound();
        // TODO : Logique du temps : dayBornIn = currentDay
        currentLifetime = Random.Range(0, 3);
        currentEnergy = GameManager.Instance.GlobalStatistics.amountOfEnergyPerDay;
    }

    public void Die(bool famine)
    {
        if(famine)
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerUnnaturalDeath);

        StartCoroutine(DieCoroutine());
    }

    private IEnumerator DieCoroutine()
    {
        _isDying = true;
        yield return 2;
        GameManager.Instance.RemoveDrollery(this);
        Destroy(gameObject);
    }

    public void Learn(DrolleryJob newJob)
    {
        StartCoroutine(LearnCoroutine(newJob));
    }

    private IEnumerator LearnCoroutine(DrolleryJob newJob)
    {
        currentState = DrolleryState.Travelling;
        var school = GameManager.Instance.TryFindClosestBuilding(transform.position, Building.BuildingType.Learn)!;
        _targetPlace = school.transform.position;

        while (currentState != DrolleryState.Waiting)
        {
            if (!school.CanGetIn())
            {
                currentState = DrolleryState.Ready;
                yield break;
            }
            yield return 0;
        }
        
        school.PlacesDisponible++;
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=1)
        {
            if (_isDying)
            {
                school.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }
        
        _spriteRenderer.enabled = false;

        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToLearn; t+=1)
        {
            if (_isDying)
            {
                school.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }

        _spriteRenderer.enabled = true;
        job = newJob;
        school.PlacesDisponible--;

        currentState = DrolleryState.Ready;

    }

    public void Age()
    {
        currentLifetime++;

        if (currentLifetime > GameManager.Instance.GlobalStatistics.lifetime)
        {
            Die(false);
        }
    }
}
