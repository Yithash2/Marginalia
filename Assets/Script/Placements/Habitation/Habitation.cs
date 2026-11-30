using UnityEngine;

namespace Placements
{
    public class Habitation : Building
    {
        [SerializeField] private int constructorNeed = 1;
        [SerializeField] private int inkNeed = 5;
        [SerializeField] private int pigmentNeed = 3;

        [SerializeField] private float timeNeed = 10;
        private void Awake()
        {
            RessourcesNeeded = new Resource(constructorNeed, inkNeed, pigmentNeed);
            NumberOfPlacesMax = 2;
            type = BuildingType.Sleep;
            TimeToConstruct = timeNeed;
        }
    }
}