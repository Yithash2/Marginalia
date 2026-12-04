using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Script.Ressource;
using UnityEngine;
using Random = UnityEngine.Random;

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
    
    public List<SimpleRessourceZone> PigmentPiles;
    public List<SimpleRessourceZone> InkVines;
    public List<LetterFieldRessource> LetterFields;

    public Vector3 GetRandomPigmentPile(out Tuple<int,int> i)
    {
        List<Tuple<Vector3, int>> notOccupied = new List<Tuple<Vector3, int>>();
        int index = 0;
        foreach (var zone in PigmentPiles)
        {
            if (!zone.CheckIfComplete())
            {
                Vector3 pos = zone.RdmPlaceToStand(out index);
                notOccupied.Add(new Tuple<Vector3, int>(pos, index));
            }
        }

        int r;
        if (notOccupied.Count != 0)
        {
            r = Random.Range(0, notOccupied.Count);
            i = new Tuple<int, int>(notOccupied[r].Item2, r);
            return notOccupied[r].Item1;
        }
        
        r = Random.Range(0, PigmentPiles.Count);
        var result = PigmentPiles[r].RdmPlaceToStand(out index);
        i = new Tuple<int, int>(index, r);
        return result;
    }
    
    public Vector3 GetRandomInkVines(out Tuple<int,int> i)
    {
        List<Tuple<Vector3, int>> notOccupied = new List<Tuple<Vector3, int>>();
        int index = 0;
        foreach (var zone in InkVines)
        {
            if (!zone.CheckIfComplete())
            {
                Vector3 pos = zone.RdmPlaceToStand(out index);
                notOccupied.Add(new Tuple<Vector3, int>(pos, index));
            }
        }

        int r = 0;
        if (notOccupied.Count != 0)
        {
            r = Random.Range(0, notOccupied.Count);
            i = new Tuple<int, int>(notOccupied[r].Item2, r);
            return notOccupied[r].Item1;
        }

        r = Random.Range(0, InkVines.Count);
        var result = InkVines[r].RdmPlaceToStand(out index);
        i = new Tuple<int, int>(index, r);
        return result;
    }
    
    public Vector3 GetRandomLetterFields(out Tuple<int,int> i)
    {
        var r = Random.Range(0, LetterFields.Count);
        var result = LetterFields[r].GetRandomLetter(out int index);
        i = new Tuple<int, int>(index, r);
        return result;
    }

    [CanBeNull]
    public Vector3 GetRessourceSource(DrolleryJob.JobType type, out Tuple<int,int> i)
    {
        switch (type)
        {
            case DrolleryJob.JobType.Glaneuse :
                return GetRandomLetterFields(out i);
            case DrolleryJob.JobType.Encreuse :
                return GetRandomInkVines(out i);
            case DrolleryJob.JobType.Broyeuse :
                return GetRandomPigmentPile(out i);
            default:
                i = new Tuple<int, int>(-1,-1);;
                return Vector3.zero;
        }
    }

    public void AddRessource(DrolleryJob.Gain amount, bool time = true)
    {
        Letters += amount.Letter * (time ? Time.deltaTime : 1);
        Inks += amount.Ink * (time ? Time.deltaTime : 1);
        Pigments += amount.Pigment * (time ? Time.deltaTime : 1);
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

    public void UnSubscribeRessource(DrolleryJob.JobType type, int i1, int i2)
    {
        switch (type)
        {
            case DrolleryJob.JobType.Broyeuse :
                PigmentPiles[i2].UnsubscribeFromZone(i1);
                break;
            case DrolleryJob.JobType.Encreuse :
                InkVines[i2].UnsubscribeFromZone(i1);
                break;
            case DrolleryJob.JobType.Glaneuse :
                LetterFields[i2].ReplaceLetter(i1);
                break;
        }
    }
}
