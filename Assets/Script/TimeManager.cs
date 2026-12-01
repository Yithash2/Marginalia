using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance {
        get; private set;
    }

    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
    }

    private void Start()
    {
        GameManager.Instance.SpawnNewDrollery();
    }
    
    public int CurrentDay { get; private set; }

    public float secondsInADay = 60;
    public float endOfdayTime = 50;
    
    public bool triggeredEndOfDay;
    
    [SerializeField, ReadOnly]
    private float _counter = 0;

    public float timeToSpawnNew = 30;
    private float _spawnCounter;

    private void Update()
    {
        _counter += Time.deltaTime;

        /*if (_counter >= endOfdayTime && !triggeredEndOfDay)
        {
            triggeredEndOfDay = true;
            GameManager.Instance.MakeEveryDrolleryTired();
        }*/

        _spawnCounter += Time.deltaTime;
        if (_spawnCounter >= timeToSpawnNew)
        {
            _spawnCounter = 0;
            GameManager.Instance.SpawnNewDrollery();
        }
        
        
        if (_counter >= secondsInADay)
        {
            _counter = 0;
            CurrentDay++;
            triggeredEndOfDay = false;
            GameManager.Instance.AgeAllDrolleries();
            GameManager.Instance.MakeMostOrAllDrolleryEat();
        }
    }

    public float DayCompletion()
    {
        return _counter / secondsInADay;
    }
}
