using UnityEngine;

[CreateAssetMenu(fileName = "Stat", menuName = "Drollery Statistics", order = 0)]
public class DrolleryStat : ScriptableObject
{
    public float timeToLearn = 20;
    public float timeToWait = 0.5f;
    public float timeSleeping = 10;

    public int lifetime = 12;

    public float amountOfEnergyPerDay = 100;
    public float energyPerSecondOfWork = 2;

    public float avancementLossPerSecondTired = 0.02f;
    public float avancementLossPerUnnaturalDeath = 2f;
    public float avancementLossPerNaturalDeath = 0;
}
