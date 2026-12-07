using UnityEngine;

namespace Placements
{
    public class Habitation : Building
    {
        [SerializeField] private float timeNeed = 10;
        private void Awake()
        {
            NumberOfMaxPlaces = 1;
            Type = BuildingType.Sleep;
            TimeToConstruct = timeNeed;
        }
    }
}