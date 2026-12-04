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

    public float distanceToTravelWhileWandering = 5;
    public Vector2 randomOfsrtWanderingDistance = new Vector2(-1, 1.5f);
    
    public float drolerySpeed = 5f;
    public Vector2 randomSpeedOffsetRange = new Vector2(-2f, 3f);
    public float droleryAccel = 2f;
    public Vector2 randomAccelOffsetRange = new Vector2(-0.5f, 1f);

    public Vector2 randomSizeRange = new Vector2(0.3f, 1.1f);
    
}
