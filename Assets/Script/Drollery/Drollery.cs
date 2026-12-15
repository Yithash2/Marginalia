using System;
using System.Collections;
using System.Collections.Generic;
using Script.Banks;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class Drollery : MonoBehaviour
{
    [SerializeField] private TextMeshPro nameTMP;
    
    private DrolleryAnimator _animator;
    
    [Header("Drollery Visual & Audio")]
    public DrollerySpecies specie;
    [SerializeField] private bool isInitial;
    public DrollerySounds sound;
    [SerializeField] private SoundPlayer source;
    [SerializeField, ReadOnly] private float pitch;

    [Header("Job")] [SerializeField] private GameObject jobParticle;
    
    [Space(20)]
    
    public DrolleryJob.JobType currentJob;
    
    
    [ReadOnly, NoName] public DrolleryJob job;
    
    public enum DrolleryState
    {
        Waiting, Travelling, Erring, Ready
    }

    public enum DrolleryVisibleState
    {
        Ennui, Travaille, Dors, Fatiguée, Étudie
    }

    private Vector3 _targetPlace;


    [Header("State")]
    [SerializeField,ReadOnly] private DrolleryState currentState = DrolleryState.Ready;

    [field: ReadOnly,SerializeField] public DrolleryVisibleState CurrentState { get; private set; } = DrolleryVisibleState.Ennui;
    private bool _tryingToSleep;
    private bool _isDying;

    [Header("Life Cycle")] [ReadOnly] public float currentEnergy = 100;
    [ReadOnly] public int currentLifetime;

    [HideInInspector]
    public bool IsPicked;

    [Serializable]
    struct WiggleParam
    {
        public float peridod;
        public float magnitude;
    }

    [Header("Movement")]
    [SerializeField] private WiggleParam wiggle;
	[SerializeField, ReadOnly] private float acceleration;
    [SerializeField, ReadOnly] private float maxSpeed;
    [SerializeField, ReadOnly] private float currentSpeed;


    private void OnValidate()
    {
        job = DrolleryJob.Jobs[currentJob];
        currentState = DrolleryState.Ready;
        _animator = GetComponentInChildren<DrolleryAnimator>();
    }

    private void OnEnable()
    {
        _animator = GetComponentInChildren<DrolleryAnimator>();
    }

    private void Start()
    {
        Spawn();
        source.PlaySound(sound.birth, pitch);
        if (isInitial && currentJob != DrolleryJob.JobType.None)
        {
            specie = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSpecie();
            _animator.ChangeSprite(specie);
            _animator.ChangeJob(currentJob);
        }
    }

    public void FixedUpdate()
    {
        if (CurrentState == DrolleryVisibleState.Dors) return;
        
        if (currentEnergy <= 0 && CurrentState != DrolleryVisibleState.Fatiguée)
        {
            currentEnergy = 0;
            _animator.IsTired(true);
            CurrentState = DrolleryVisibleState.Fatiguée;
        }
        
        if (CurrentState == DrolleryVisibleState.Fatiguée)
        {
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerSecondTired *
                                                  Time.fixedDeltaTime);
            
            source.PlaySound(sound.tired, pitch);
            
            if(!_tryingToSleep)
                TryToGoSleep();
        }

        if (IsPicked)
        {
            _animator.ChangeState(DrolleryAnimator.AnimatorState.Iddle);
            if (currentState == DrolleryState.Erring)
            {
                currentState = DrolleryState.Ready;
            }
            return;
        }
        
        
        
        switch (currentState)
        {
            case DrolleryState.Travelling :
                Travel();
                break;
            case DrolleryState.Ready :
               
                if (CurrentState == DrolleryVisibleState.Fatiguée)
                {
                    if(_tryingToSleep) return;
                    FindNewPlaceToTravel();
                    currentState = DrolleryState.Erring;
                }else if (currentJob == DrolleryJob.JobType.None)
                {
                    FindNewPlaceToTravel();
                    CurrentState = DrolleryVisibleState.Ennui;
                    currentState = DrolleryState.Erring;
                }
                else
                {
                    if (currentJob != DrolleryJob.JobType.Enlumineuse)
                        Working();
                    else
                        Build();
                }
                break;
            case DrolleryState.Erring : 
                Erring();
                break;
            
        }
        
    }
    
    public void TextTransparency(float t)
    {
        nameTMP.gameObject.SetActive(t <= 1);

        nameTMP.color = new Color(nameTMP.color.r, nameTMP.color.g, nameTMP.color.b, 1-(t > 1 ? 1 : (t < 0) ? 0 : t));
    }

    private float _velocity;

    private void Travel()
    {
        Move();

        if (Vector2.Distance(transform.position, _targetPlace) < 0.2f)
        {
            currentSpeed = 0;
            _animator.ChangeState(DrolleryAnimator.AnimatorState.Iddle);
            currentState = DrolleryState.Waiting;
        }
    }

    private bool _isTransitionning;
    private IEnumerator ChangeStateIn(float seconds, DrolleryState state)
    {
        yield return new WaitForSeconds(seconds);

        currentState = state;
        _isTransitionning = false;
    }

    private void Move(float mult = 1)
    {
        currentSpeed += acceleration * Time.deltaTime;
        currentSpeed = Mathf.Clamp(currentSpeed, 0, maxSpeed * mult);
        _animator.ChangeState(DrolleryAnimator.AnimatorState.Walking);
        _animator.SetWalkMagnitude(currentSpeed * mult);
        var direction = (Vector2)(_targetPlace- transform.position).normalized;
        _animator.Flip(direction.x >= 0);
        var normal = new Vector2(-direction.y, direction.x);
        transform.position += (Vector3)
            (direction * (currentSpeed * Time.deltaTime)  + normal * (Mathf.Sin(Time.fixedTime * wiggle.peridod*mult) * wiggle.magnitude * mult));
    }

    private void FindNewPlaceToTravel()
    {
        var rdmH = Random.Range(0.2f, 0.8f);
        var rdmV = Random.Range(0.2f, 0.8f);

        var pos = Camera.main.ViewportToWorldPoint(new Vector3(rdmH, rdmV));
        pos.z = 0;
        var direction = (pos - transform.position).normalized;
        var offset = Random.Range(GameManager.Instance.GlobalStatistics.randomOfsrtWanderingDistance.x,
            GameManager.Instance.GlobalStatistics.randomOfsrtWanderingDistance.y);
        _targetPlace = direction * (GameManager.Instance.GlobalStatistics.distanceToTravelWhileWandering + offset) + transform.position;
    }

    private void Erring()
    {
        if (Vector2.Distance(transform.position, _targetPlace) < 0.3f && !_isTransitionning)
        {
            currentSpeed = 0;
            _animator.ChangeState(DrolleryAnimator.AnimatorState.Iddle);
            _isTransitionning = true;
            StartCoroutine(ChangeStateIn(GameManager.Instance.GlobalStatistics.timeToWait, DrolleryState.Ready));
        }else if (!_isTransitionning)
        {
            Move(0.25f);
        }
    }

    public void Build()
    {
        var build = GameManager.Instance.TryWorkOnNextBuild();
        if(build && build.CanWorkOnIt())
            StartCoroutine(BuildCoroutine(build));
        else
        {
            FindNewPlaceToTravel();
            currentState = DrolleryState.Erring;
            CurrentState = DrolleryVisibleState.Ennui;
        }
    }

    private IEnumerator BuildCoroutine(Building build)
    {
        _targetPlace = build.transform.position;
        currentState = DrolleryState.Travelling;
        CurrentState = DrolleryVisibleState.Travaille;
        
        while (currentState != DrolleryState.Waiting)
        {
            if (!build.CanWorkOnIt())
            {
                currentState = DrolleryState.Ready;
                yield break;
            }
            yield return 0;
        }
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            if (!build.CanWorkOnIt())
            {
                currentState = DrolleryState.Ready;
                yield break;
            }
            yield return 0;
        }

        build.numberOfBuilderBuilding++;
        GameManager.Instance.CheckConstruction(build);
        source.PlaySound(sound.work, pitch);

        while (build.IsGettingPlaced)
        {
            if (IsPicked || CurrentState == DrolleryVisibleState.Fatiguée || _isDying)
            {
                if (build.numberOfBuilderBuilding == build.RessourcesNeeded.builderNeeded)//Laissez la place a nouveau
                {
                    build.numberOfBuilderBuilding--;
                    GameManager.Instance.AddBuildingBack(build);
                }else 
                    build.numberOfBuilderBuilding--;
                
                source.StopPlaying();
                source.PlaySound(sound.stopWorking, pitch);
                currentState = DrolleryState.Ready;
                yield break;
            }
            
            currentEnergy -= GameManager.Instance.GlobalStatistics.energyPerSecondOfWork * Time.deltaTime;
            yield return 0;
        }
        
        source.StopPlaying();
        source.PlaySound(sound.stopWorking, pitch);
        
        currentState = DrolleryState.Ready;
    }

    public void Working()
    {
        StartCoroutine(WorkCoroutine());
    }

    private IEnumerator WorkCoroutine()
    {
        float ressourceCounter = 0;

        CurrentState = DrolleryVisibleState.Travaille;
        
        Tuple<int,int> index;
        var go = GameManager.Instance.RessourceManager.GetRessourceSource(currentJob,out index);
        
        _targetPlace = go;
        currentState = DrolleryState.Travelling;

        while (currentState != DrolleryState.Waiting)
        {
            if (IsPicked)
            {
                currentState = DrolleryState.Travelling;
            }
            ressourceCounter += Time.deltaTime;
            yield return 0;
        }
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            if (IsPicked)
            {
                currentState = DrolleryState.Travelling;
                yield break;
            }
            
            yield return 0;
        }
        
        while (CurrentState != DrolleryVisibleState.Fatiguée)
        {
            if (IsPicked)
            {
                source.StopPlaying();
                currentState = DrolleryState.Travelling;
            }

            if (Vector2.Distance(transform.position, _targetPlace) <= 0.2f)
            {
                currentEnergy -= GameManager.Instance.GlobalStatistics.energyPerSecondOfWork * Time.deltaTime;
                
                ressourceCounter += Time.deltaTime;
                
                if (currentJob == DrolleryJob.JobType.Glaneuse)
                {

                    
                    if(ressourceCounter >= 5)
                    {
                        source.PlaySound(sound.work, pitch);
                        GameManager.Instance.RessourceManager.UnSubscribeRessource(currentJob, index.Item1, index.Item2);
                        GameManager.Instance.RessourceManager.AddRessource(job.GainPerCycle * GameManager.Instance.CurrentJobMult(this), false);
                        Instantiate(jobParticle,transform.position, jobParticle.transform.rotation); 
                        currentState = DrolleryState.Ready;
                        yield break;
                    }
                }
                else
                {
                    GameManager.Instance.RessourceManager.AddRessource(job.GainPerCycle * GameManager.Instance.CurrentJobMult(this) / job.cycle);
                    if (ressourceCounter >= job.cycle)
                    {
                        ressourceCounter = 0;
                        source.PlaySound(sound.work, pitch);
                        Instantiate(jobParticle,transform.position, jobParticle.transform.rotation); 
                    }
                }
            }
            yield return 0;
        }
        
        source.StopPlaying();
        source.PlaySound(sound.stopWorking, pitch);
        
        currentState = DrolleryState.Ready;
        GameManager.Instance.RessourceManager.UnSubscribeRessource(currentJob, index.Item1, index.Item2);
    }
    
    public void TryToGoSleep()
    {
        Building appartCity =
            GameManager.Instance.TryFindBuilding(Building.BuildingType.Sleep);
        
        if (appartCity)
        {
            _tryingToSleep = true;
            appartCity.placesOccuper++;
            currentState = DrolleryState.Travelling;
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
                appartCity.placesOccuper--;
                yield break;
            }
            currentState = DrolleryState.Travelling;
            _targetPlace = appartCity.transform.position;
            
            yield return 0;
        }
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                appartCity.placesOccuper--;
                yield break;
            }
            
            yield return 0;
        }
        _animator.IsVisible(false);
        CurrentState = DrolleryVisibleState.Dors;

        source.PlaySound(sound.sleepy, pitch);
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeSleeping; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                appartCity.placesOccuper--;
                yield break;
            }
            
            yield return 0;
        }
        
        source.StopPlaying();

        _animator.IsVisible(true);
        
        currentEnergy = GameManager.Instance.GlobalStatistics.amountOfEnergyPerDay;
        appartCity.placesOccuper--;
        _animator.IsTired(false);
        currentState = DrolleryState.Ready;
        CurrentState = DrolleryVisibleState.Ennui;
        _tryingToSleep = false;

    }

    public void PlayEating()
    {
        source.PlaySound(sound.eating, pitch);
    }

    public void Spawn()
    {
        GameManager.Instance.AddDrollery(this);
        pitch = Random.Range(0.7f, 1.5f);
        name = GameManager.Instance.TheAmazingDrolleryBank.GetRandomName();
        sound = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSound();
        currentLifetime = Random.Range(0, 3);
        var stat = GameManager.Instance.GlobalStatistics;
        maxSpeed = stat.drolerySpeed + Random.Range(stat.randomSpeedOffsetRange.x, stat.randomSpeedOffsetRange.y);
        acceleration = stat.droleryAccel + Random.Range(stat.randomAccelOffsetRange.x, stat.randomAccelOffsetRange.y);
        currentEnergy = GameManager.Instance.GlobalStatistics.amountOfEnergyPerDay;
        currentState = DrolleryState.Ready;
        nameTMP.text = name;
        var sizeRange = GameManager.Instance.GlobalStatistics.randomSizeRange;
        var size = Random.Range(sizeRange.x, sizeRange.y);
        transform.localScale = new Vector3(size, size, size);
    }

    public void Die(bool famine)
    {
        if (famine)
        {
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerUnnaturalDeath);
            source.PlaySound(sound.famine, pitch);
        }
        else
        {
            source.PlaySound(sound.death, pitch);
        }

        StartCoroutine(DieCoroutine());
    }

    private IEnumerator DieCoroutine()
    {
        _isDying = true;
        yield return 2;
        GameManager.Instance.RemoveDrollery(this);
        Destroy(gameObject);
    }

    #region Learn
    public void Learn(DrolleryJob newJob)
    {
        StartCoroutine(LearnCoroutine(newJob));
    }
    
    private IEnumerator LearnCoroutine(DrolleryJob newJob)
    {
        source.PlaySound(sound.goToSchool, pitch);
        currentState = DrolleryState.Travelling;
        var school = GameManager.Instance.TryFindBuilding(Building.BuildingType.Learn)!;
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
        
        school.placesOccuper++;
        
        CurrentState = DrolleryVisibleState.Étudie;
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                school.placesOccuper--;
                yield break;
            }
            
            yield return 0;
        }
        
        _animator.IsVisible(false);
        
        source.PlaySound(sound.learning, pitch);
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToLearn; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                school.placesOccuper--;
                yield break;
            }
            
            yield return 0;
        }

        source.StopPlaying();
        source.PlaySound(sound.outOfSchool, pitch);
        _animator.IsVisible(true);
        GameManager.Instance.UpdateRole(currentJob, newJob.type);
        currentJob = newJob.type;
        job = newJob;
        school.placesOccuper--;
        specie = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSpecie();
        _animator.ChangeSprite(specie);
        _animator.ChangeJob(currentJob);
        currentState = DrolleryState.Ready;

    }
    
    #endregion
    
    public void OnSelect()
    {
        source.PlaySound(sound.select, pitch);
        _animator.OnSelected(true);
    }

    public void OnDeselect()
    {
        _animator.OnSelected(false);
    }

    public void Age()
    {
        currentLifetime++;

        if (currentLifetime > GameManager.Instance.GlobalStatistics.lifetime)
        {
            Die(false);
        }
    }

    public bool IsPickable()
    {
        return CurrentState != DrolleryVisibleState.Dors && CurrentState != DrolleryVisibleState.Étudie;
    }
}
