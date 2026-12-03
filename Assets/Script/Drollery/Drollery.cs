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
    
    [SerializeField] SpriteRenderer spriteRenderer;
    private DrolleryAnimator _animator;
    
    [Header("Drollery Visual & Audio")]
    public DrollerySpecies specie;
    public DrollerySounds sound;
    [SerializeField] private SoundPlayer source;

    [Header("Job")]
    public DrolleryJob.JobType currentJob;
    
    [ReadOnly, NoName] public DrolleryJob job;

    [SerializeField] private SpriteRenderer jobIndicator;
    [SerializeField] private Sprite[] jobSprite;
    
    public enum DrolleryState
    {
        Waiting, Travelling, Erring, Ready
    }

    private Vector3 _targetPlace;


    [Header("State")]
    [ReadOnly] public DrolleryState currentState = DrolleryState.Ready;
    [ReadOnly] public bool isTired;
    [ReadOnly] public bool isSleeping;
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
    private float _speed;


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
        source.PlaySound(sound.birth);
    }

    public void FixedUpdate()
    {
        if (isSleeping) return;
        
        if (currentEnergy <= 0)
        {
            currentEnergy = 0;
            isTired = true;
        }
        
        if (isTired)
        {
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerSecondTired *
                                                  Time.fixedDeltaTime);
            if(!_tryingToSleep)
                TryToGoSleep();
        }
        
        if (IsPicked) return;
        
        switch (currentState)
        {
            case DrolleryState.Travelling :
                print("Travelling");
                Travel();
                break;
            case DrolleryState.Ready :
                if (isTired)
                {
                    FindNewPlaceToTravel();
                    currentState = DrolleryState.Erring;
                }else if (currentJob == DrolleryJob.JobType.None)
                {
                    FindNewPlaceToTravel();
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

    private void Travel()
    {
        Move();

        if (Vector2.Distance(transform.position, _targetPlace) < 0.2f)
        {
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
        _animator.ChangeState(DrolleryAnimator.AnimatorState.Walking);
        _animator.SetWalkMagnitude(_speed * mult);
        var direction = (Vector2)(_targetPlace- transform.position).normalized;
        var normal = new Vector2(-direction.y, direction.x);
        transform.position += (Vector3)
            (direction * (_speed * mult * Time.deltaTime)  + normal * (Mathf.Sin(Time.fixedTime * wiggle.peridod*mult) * wiggle.magnitude * mult));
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
        var build = GameManager.Instance.WorkOnNextBuild();
        if(build)
            StartCoroutine(BuildCoroutine(build));
        else
        {
            FindNewPlaceToTravel();
            currentState = DrolleryState.Erring;
        }
    }

    private IEnumerator BuildCoroutine(Building build)
    {
        _targetPlace = build.transform.position;
        currentState = DrolleryState.Travelling;
        
        while (currentState != DrolleryState.Waiting)
        {
            yield return 0;
        }
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            yield return 0;
        }

        build.numberOfBuilderBuilding++;
        GameManager.Instance.CheckConstruction(build);

        while (build.IsGettingPlaced)
        {
            if (IsPicked ||isTired || _isDying)
            {
                if (build.numberOfBuilderBuilding == build.RessourcesNeeded.BuilderNeeded)
                {
                    build.numberOfBuilderBuilding--;
                    GameManager.Instance.AddBuildingBack(build);
                }else
                    build.numberOfBuilderBuilding--;
                
                currentState = DrolleryState.Ready;
                yield break;
            }
            
            currentEnergy -= GameManager.Instance.GlobalStatistics.energyPerSecondOfWork * Time.deltaTime * GameManager.Instance.CurrentJobMult(this);
            yield return 0;
        }
        
        currentState = DrolleryState.Ready;
    }

    public void Working()
    {
        StartCoroutine(WorkCoroutine());
    }

    private IEnumerator WorkCoroutine()
    {
        Tuple<int,int> index;
        var go = RessourceManager.Instance.GetRessourceSource(currentJob,out index);
        
        _targetPlace = go;
        currentState = DrolleryState.Travelling;

        while (currentState != DrolleryState.Waiting)
        {
            if (IsPicked)
            {
                currentState = DrolleryState.Travelling;
            }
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
        
        float ressourceCounter = 0;
        while (!isTired)
        {
            
            if (IsPicked)
            {
                currentState = DrolleryState.Travelling;
            }

            if (Vector2.Distance(transform.position, _targetPlace) <= 0.2f)
            {
                currentEnergy -= GameManager.Instance.GlobalStatistics.energyPerSecondOfWork * Time.deltaTime * GameManager.Instance.CurrentJobMult(this);
                RessourceManager.Instance.AddRessource(job.GainPerCycle);
                
                if (currentJob == DrolleryJob.JobType.Glaneuse)
                {
                    if (ressourceCounter < 1)
                    {
                        ressourceCounter += Time.deltaTime;
                    }
                    else
                    {
                        RessourceManager.Instance.UnSubscribeRessource(currentJob, index.Item1, index.Item2);
                        currentState = DrolleryState.Ready;
                        yield break;
                    }
                }
            }
            yield return 0;
        }

        RessourceManager.Instance.UnSubscribeRessource(currentJob, index.Item1, index.Item2);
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
            
            yield return 0;
        }
        
        
        isSleeping = true;

        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                appartCity.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }
        
        spriteRenderer.enabled = false;
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeSleeping; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                appartCity.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }

        spriteRenderer.enabled = true;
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
        sound = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSound();
        currentLifetime = Random.Range(0, 3);
        var stat = GameManager.Instance.GlobalStatistics;
        _speed = stat.drolerySpeed + Random.Range(stat.randomSpeedOffsetRange.x, stat.randomSpeedOffsetRange.y);
        currentEnergy = GameManager.Instance.GlobalStatistics.amountOfEnergyPerDay;
        currentState = DrolleryState.Ready;
        nameTMP.text = name;
    }

    public void Die(bool famine)
    {
        if(famine)
            GameManager.Instance.RemoveAvancement(GameManager.Instance.GlobalStatistics.avancementLossPerUnnaturalDeath);

        StartCoroutine(DieCoroutine());
    }

    private IEnumerator DieCoroutine()
    {

        source.PlaySound(sound.death);
        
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
        source.PlaySound(sound.goToSchool);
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
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToWait; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                school.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }
        
        spriteRenderer.enabled = false;

        
        if(Random.Range(0f, 1f) < sound.chancesToMakeLearnNoise)
            source.PlaySound(sound.learning);
        
        for (float t = 0; t < GameManager.Instance.GlobalStatistics.timeToLearn; t+=Time.deltaTime)
        {
            if (_isDying)
            {
                school.PlacesDisponible--;
                yield break;
            }
            
            yield return 0;
        }

        source.PlaySound(sound.outOfSchool);
        spriteRenderer.enabled = true;
        currentJob = newJob.type;
        job = newJob;
        school.PlacesDisponible--;
        specie = GameManager.Instance.TheAmazingDrolleryBank.GetRandomSpecie();
        spriteRenderer.sprite = specie.Sprite;
        jobIndicator.sprite = jobSprite[(int)currentJob];
        currentState = DrolleryState.Ready;

    }

    public void OnSelect()
    {
        source.PlaySound(sound.select);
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
