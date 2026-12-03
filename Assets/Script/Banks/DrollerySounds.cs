using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Sounds", menuName = "DrolleryBanks/Sounds", order = 1)]
public class DrollerySounds : ScriptableObject
{
    public Sound birth;
    public Sound death;
    public Sound select;
    public Sound goToSchool;
    public Sound outOfSchool;
    public Sound step;
    public Sound work;
    [Range(0,1)]public float chancesToMakeLearnNoise;
    public Sound learning;
    public Sound stopWorking;
    public Sound sleepy;
    public Sound eating;
    public Sound tired;
    public Sound famine;
    

}

[Serializable]
public struct Sound
{
    public AudioClip clip;
    public bool loops;
    public float distance;
    public int priority;
    public bool canBePlayedWithOtherSound;
    [Range(0,1)] public float chance;
}
