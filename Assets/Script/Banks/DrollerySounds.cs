using System;
using UnityEngine;
using Random = System.Random;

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
    public AudioClip[] clips;
    public bool loops;
    public float distance;
    public int priority;
    public bool canBePlayedWithOtherSound;
    public bool canBeInterupted;
    [Range(0,1)] public float chance;
    [Range(0,1)] public float volume;

    public AudioClip clip => clips[UnityEngine.Random.Range(0, clips.Length)];
}
