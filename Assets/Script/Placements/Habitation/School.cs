using UnityEngine;

public class School : Building
{
    [SerializeField] private int constructorNeed = 1;
    [SerializeField] private int inkNeed = 8;
    [SerializeField] private int pigmentNeed = 6;
    
    [SerializeField] private float timeNeed = 15;
    
    private void Awake()
    {
        RessourcesNeeded = new Resource(constructorNeed, inkNeed, pigmentNeed);
        NumberOfPlacesMax = 2;
        type = BuildingType.Learn;
        TimeToConstruct = timeNeed;
    }
}
