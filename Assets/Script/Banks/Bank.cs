using System;
using System.Collections.Generic;
using UnityEngine;

namespace Script.Banks
{
    [CreateAssetMenu(fileName = "Bank", menuName = "DrolleryBanks/Bank", order = 2)]
    public class Bank : ScriptableObject
    {
        public List<DrollerySounds> SoundBank = new List<DrollerySounds>();
        public List<DrollerySpecies> SpeciesBank = new List<DrollerySpecies>();
        public List<String> NameBank = new List<string>();

        public DrollerySounds GetRandomSound()
        {
            int random = UnityEngine.Random.Range(0, SoundBank.Count - 1);
            return SoundBank[random];
        }
        
        public DrollerySpecies GetRandomSpecie()
        {
            int random = UnityEngine.Random.Range(0, SpeciesBank.Count - 1);
            return SpeciesBank[random];
        }
        
        public String GetRandomName()
        {
            int random = UnityEngine.Random.Range(0, NameBank.Count - 1);
            return NameBank[random];
        }
    }
}