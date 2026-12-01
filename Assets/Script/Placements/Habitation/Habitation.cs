using UnityEngine;

namespace Placements
{
    public class Habitation : Building
    {
        [SerializeField] private float timeNeed = 10;
        private void Awake()
        {
            NumberOfMaxPlaces = 2;
            type = BuildingType.Sleep;
            TimeToConstruct = timeNeed;
        }
    }
}