using UnityEngine;

namespace Placements
{
    public class Garden : Building
    {
        [SerializeField] private int constructorNeed = 2;
        [SerializeField] private int inkNeed = 12;
        [SerializeField] private int pigmentNeed = 8;
        
        [SerializeField] private float timeNeed = 15;
        
        private void Awake()
        {
            RessourcesNeeded = new Resource(constructorNeed, inkNeed, pigmentNeed);
            type = BuildingType.Garden;
            TimeToConstruct = timeNeed;
        }
    }
}