using System.Collections.Generic;
using JetBrains.Annotations;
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

    public float Letters;
    public float Inks;
    public float Pigments;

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

    [CanBeNull]
    public GameObject GetRessourceSource(DrolleryJob.JobType type)
    {
        switch (type)
        {
            case DrolleryJob.JobType.Glaneuse :
                return GetRandomLetterFields();
            case DrolleryJob.JobType.Encreuse :
                return GetRandomInkVines();
            case DrolleryJob.JobType.Broyeuse :
                return GetRandomPigmentPile();
            default:
                return null;
        }
    }

    public void AddRessource(DrolleryJob.Gain amount)
    {
        Letters += amount.Letter * Time.deltaTime;
        Inks += amount.Ink * Time.deltaTime;
        Pigments += amount.Pigment * Time.deltaTime;
    }


    public void RemoveRessource(int ink, int pigment)
    {
        Inks -= ink;
        Pigments -= pigment;
    }
    public bool HasEnoughToBuild(Resource resource)
    {
        return resource.InkNeeded <= Inks &&
               resource.PigmentNeeded <= Pigments &&
               resource.BuilderNeeded <= GameManager.Instance.NumberOfBuilders;
    }
}
