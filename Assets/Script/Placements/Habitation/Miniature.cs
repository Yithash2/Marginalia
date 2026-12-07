using Placements;
using UnityEngine;
public class Miniature : Building
{
    [SerializeField] private float timeNeed = 30;

    [SerializeField] private float amountGiven = 0.12f;
    
    private void Awake()
    {
        Type = BuildingType.Miniature;
        TimeToConstruct = timeNeed;
        HasAnAbility = true;
    }
    
    public override void Ability()
    {
        print("ZZZZZZ");
        GameManager.Instance.AddAvancement(amountGiven * Time.deltaTime);
    }
}
