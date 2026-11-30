using System;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;
using Script.Banks;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; protected set; }

    private List<Building> _buildingPlaces;
    public int NumberOfGarden { get; private set; }

    private List<Drollery> _drolleries;
    [SerializeField] private GameObject _drolleryPrefab;
    public float Avancement { get; private set; }

    public Bank TheAmazingDrolleryBank;
    public DrolleryStat GlobalStatistics;
    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
        _buildingPlaces = new List<Building>();
        _drolleries = new List<Drollery>();
    }

    public bool CanAddBuilding(Building build)
    {
        if (build.type == Building.BuildingType.Garden)
        {
            if (NumberOfGarden == 3)
                return false;
        }

        return true;
    }

    public void AddBuilding(Building build)
    {
        if (build.type == Building.BuildingType.Garden)
        {
            if (NumberOfGarden <= 3)
                NumberOfGarden++;
            else
                return;
        }
        
        _buildingPlaces.Add(build);
    }
    public void AddToAvancement(float value)
    {
        value = value < 0 ? 0 : (value > 100) ? 100 : value;

        if (Avancement >= 100)
        {
            Avancement = 100;
        }
        else
        {
            Avancement += value;
        }
    }

    public void RemoveAvancement(float value)
    {
        value = value < 0 ? 0 : (value > 100) ? 100 : value;

        if (Avancement <= 0)
        {
            Avancement = 0;
        }
        else
        {
            Avancement -= value;
        }
    }

    [CanBeNull]
    public Building TryFindClosestBuilding(Vector3 position, Building.BuildingType type)
    {
        Building closest = null;
        float distance = -1;
        foreach (var build in _buildingPlaces)
        {
            if (build.type == type)
            {
                if ((Vector2.Distance(position, build.transform.position) < distance || distance < 0) && build.CanGetIn())
                {
                    distance = Vector2.Distance(position, build.transform.position);
                    closest = build;
                }
            }
        }

        return closest;
    }

    public void MakeEveryDrolleryTired()
    {
        foreach (var drollery in _drolleries)
        {
            drollery.isTired = true;
            drollery.currentEnergy = 0;
        }
    }

    public void MakeMostOrAllDrolleryEat()
    {
        if (RessourceManager.Instance.Letters == 0) {
            //TODO : You Lose
            return;
        }
        
        if (RessourceManager.Instance.Letters < _drolleries.Count) {
            var difference = _drolleries.Count - RessourceManager.Instance.Letters;
            var copy = new List<Drollery>(_drolleries);
            for (int i = 0; i < difference; i++) {
                var rdmIndex = Random.Range(0, copy.Count);
                copy[rdmIndex].Die(true);
            }
        }
    }

    public void AgeAllDrolleries()
    {
        foreach (var drollery in _drolleries)
        {
            drollery.Age();
        }
    }
    public void SpawnNewDrollery()
    {
        var rdmH = Random.Range(0.2f, 0.8f);
        var rdmV = Random.Range(0.2f, 0.8f);

        var pos = Camera.main.ViewportToWorldPoint(new Vector3(rdmH, rdmV));
        pos.z = 0;
        Instantiate(_drolleryPrefab, pos, Quaternion.identity);
    }

    public void AddDrollery(Drollery drollery)
    {
        _drolleries.Add(drollery);
    }

    public void RemoveDrollery(Drollery drollery)
    {
        _drolleries.Remove(drollery);
    }
}
