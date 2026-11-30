using System.Collections.Generic;
using UnityEngine;

public class RessourceManager : MonoBehaviour
{
    public static RessourceManager Instance {
        get; private set;
    }

    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
    }

    public int Letters;
    public int Inks;
    public int Pigments;

    public int TotalDrolleryCount;
    
    public List<GameObject> PigmentPiles;
    public List<GameObject> InkVines;
    public List<GameObject> LetterFields;

    public GameObject GetRandomPigmentPile()
    {
        return PigmentPiles[Random.Range(0, PigmentPiles.Count - 1)];
    }
    
    public GameObject GetRandomInkVines()
    {
        return InkVines[Random.Range(0, InkVines.Count - 1)];
    }
    
    public GameObject GetRandomLetterFields()
    {
        return LetterFields[Random.Range(0, LetterFields.Count - 1)];
    }
}
