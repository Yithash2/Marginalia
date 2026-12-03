using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Script.Banks
{
    [CreateAssetMenu(fileName = "Bank", menuName = "DrolleryBanks/Bank", order = 2)]
    public class Bank : ScriptableObject
    {
        public List<DrollerySounds> SoundBank = new List<DrollerySounds>();
        public List<DrollerySpecies> SpeciesBank = new List<DrollerySpecies>();
        public List<String> NameBank = new List<string>();

        public List<PageText> story = new List<PageText>();

        public DrollerySounds GetRandomSound()
        {
            int random = UnityEngine.Random.Range(0, SoundBank.Count);
            return SoundBank[random];
        }
        
        public DrollerySpecies GetRandomSpecie()
        {
            int random = UnityEngine.Random.Range(0, SpeciesBank.Count);
            return SpeciesBank[random];
        }
        
        public String GetRandomName()
        {
            int random = UnityEngine.Random.Range(0, NameBank.Count);
            return NameBank[random];
        }
    }
}