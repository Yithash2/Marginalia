using UnityEngine;
public class Librarby : Building
{
    [SerializeField] private int constructorNeed = 2;
    [SerializeField] private int inkNeed = 12;
    [SerializeField] private int pigmentNeed = 8;
    
    [SerializeField] private float timeNeed = 20;
    
    [SerializeField] private float amountGiven = 0.05f;
    private void Awake()
    {
        RessourcesNeeded = new Resource(constructorNeed, inkNeed, pigmentNeed);
        type = BuildingType.Library;
        TimeToConstruct = timeNeed;
        HasAnAbility = true;
    }

    public override void Ability()
    {
        GameManager.Instance.AddToAvancement(amountGiven * Time.deltaTime);
    }
}
