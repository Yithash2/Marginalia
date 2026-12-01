using UnityEngine;

namespace Placements
{
    public class Garden : Building
    {
        [SerializeField] private float timeNeed = 15;

        [SerializeField, Range(0,200)] private float paperPickerEffectivenessAddPourcentage = 20;
        
        private void Awake()
        {
            type = BuildingType.Garden;
            TimeToConstruct = timeNeed;
        }

        public override void PlacedEffect()
        {
            GameManager.Instance.currentMultPagePicker += paperPickerEffectivenessAddPourcentage / 100;
        }
    }
}