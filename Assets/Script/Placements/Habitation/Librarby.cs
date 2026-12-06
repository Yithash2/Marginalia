using UnityEngine;
public class Librarby : Building
{
    [SerializeField] private float timeNeed = 20;
    
    [SerializeField] private float amountGiven = 0.05f;
    private void Awake()
    {
        type = BuildingType.Library;
        TimeToConstruct = timeNeed;
        HasAnAbility = true;
    }

    public override void Ability()
    {
        print("ZZZZZZ");
        GameManager.Instance.AddAvancement(amountGiven * Time.deltaTime);
    }
}
