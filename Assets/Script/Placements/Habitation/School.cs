using UnityEngine;

public class School : Building
{
    
    [SerializeField] private float timeNeed = 15;
    
    private void Awake()
    {
        NumberOfMaxPlaces = 2;
        Type = BuildingType.Learn;
        TimeToConstruct = timeNeed;
    }
}
