using UnityEngine;

namespace Script.Banks
{
    [CreateAssetMenu(fileName = "Sounds", menuName = "DrolleryBanks/Sounds", order = 1)]
    public class DrollerySounds : ScriptableObject
    {
        public AudioClip birth;
        public AudioClip death;
        public AudioClip select;
        public AudioClip goToSchool;
        public AudioClip outOfSchool;
        public AudioClip step;
        public AudioClip work;
        public AudioClip learning;
        public AudioClip stopWorking;
        public AudioClip sleepy;
        public AudioClip eating;
        public AudioClip tired;
        public AudioClip famine;
    }
}