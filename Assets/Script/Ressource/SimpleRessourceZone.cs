using System;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class SimpleRessourceZone : MonoBehaviour
{
    [Serializable]
    struct StandZone
    {
        public Transform transform;
        public bool occupied;
    }
    
    [SerializeField] private StandZone[] placeToStand;
    public bool completelyOccupied;

    public Vector3 RdmPlaceToStand(out int index)
    {
        for (int i = 0; i < placeToStand.Length; i++)
        {
            if (!placeToStand[i].occupied)
            {
                placeToStand[i].occupied = true;
                index = i;
                return placeToStand[i].transform.position;
            }
        }
        
        int r = Random.Range(0, placeToStand.Length);
        index = r;
        return placeToStand[r].transform.position;
    }

    public bool CheckIfComplete()
    {
        bool b = true;
        foreach (var zone in placeToStand)
        {
            if (!zone.occupied)
            {
                return false;
            }
        }

        completelyOccupied = true;

        return true;
    }

    public void UnsubscribeFromZone(int i)
    {
        i = i < 0 ? 0 : (i >= placeToStand.Length) ? placeToStand.Length - 1 : i;
        placeToStand[i].occupied = false;
    }
}
