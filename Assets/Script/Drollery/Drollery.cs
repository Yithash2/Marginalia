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

    [ReadOnly] public DrolleryState currentState;
    [ReadOnly] public bool isTired;
    [ReadOnly] public bool isSleeping;
    [ReadOnly] public bool tryingToSleep;

    [ReadOnly] public float currentEnergy;

    [ReadOnly] public int dayBornIn;
    [ReadOnly] public int currentLifetime;

    private void OnValidate()
    {
        job = DrolleryJob.Jobs[currentJob];
    }

    public void FixedUpdate()
    {
        if (isSleeping) return;
        
        if (isTired)
        {
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerSecondTired *
                                                  Time.fixedDeltaTime);
            if(!tryingToSleep)
                TryToGoSleep();
        }
        
        switch (currentState)
        {
            case DrolleryState.Travelling :
                Travel();
                break;
            case DrolleryState.Ready :
                if (isTired){
                    currentState = DrolleryState.Erring;
                }else if (currentJob == DrolleryJob.JobType.None){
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
        
        
    }

    public void Travel()
    {
        
    }

    public void Erring()
    {
        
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
            tryingToSleep = true;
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
            if (!appartCity.CanGetIn())
            {
                currentState = DrolleryState.Ready;
                tryingToSleep = false;
                yield break;
            }
            
            yield return 0;
        }
        
        
        isSleeping = true;
        
        yield return new WaitForSeconds(GameManager.Instance.GlobalStatistics.timeToWait);
        
        _spriteRenderer.enabled = false;

        yield return new WaitForSeconds(GameManager.Instance.GlobalStatistics.timeSleeping);

        _spriteRenderer.enabled = true;
        isSleeping = false;
        currentEnergy = GameManager.Instance.GlobalStatistics.amountOfEnergyPerDay;
        isTired = false;
        appartCity.PlacesDisponible--;
        currentState = DrolleryState.Ready;
        tryingToSleep = false;

    }

    public void Spawn()
    {
        name = GameManager.Instance.TheAmazingDrolleryBank.GetRandomName();
        specie = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSpecie();
        sound = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSound();
        // TODO : Logique du temps : dayBornIn = currentDay
        currentLifetime = Random.Range(0, 3);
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
        
        yield return new WaitForSeconds(GameManager.Instance.GlobalStatistics.timeToWait);
        
        _spriteRenderer.enabled = false;

        yield return new WaitForSeconds(GameManager.Instance.GlobalStatistics.timeToLearn);

        _spriteRenderer.enabled = true;
        job = newJob;
        school.PlacesDisponible--;

        currentState = DrolleryState.Ready;

    }
}
