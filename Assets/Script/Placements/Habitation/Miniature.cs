using UnityEngine;
public class Miniature : Building
{
    [SerializeField] private int constructorNeed = 3;
    [SerializeField] private int inkNeed = 20;
    [SerializeField] private int pigmentNeed = 16;
    
    [SerializeField] private float timeNeed = 30;
    
    private void Awake()
    {
        RessourcesNeeded = new Resource(constructorNeed, inkNeed, pigmentNeed);
        type = BuildingType.Miniature;
        TimeToConstruct = timeNeed;
        HasAnAbility = true;
    }
    
    public override void Ability()
    {
        
    }
}
