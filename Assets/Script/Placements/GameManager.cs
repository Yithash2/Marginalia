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
    private PriorityQueue<Building> _buildingsUnderConstruction;
    public int NumberOfGarden { get; private set; }

    private List<Drollery> _drolleries;
    public int NumberOfBuilders;

    public float currentMultPagePicker = 1;
    public float currentMultInkMakers = 1;
    public float currentMultPigmentCrusher = 1;

    public bool hasSchool;
    
    [SerializeField] private GameObject _drolleryPrefab;
    public float Avancement { get; private set; }

    public Bank TheAmazingDrolleryBank;
    public DrolleryStat GlobalStatistics;
    
    public bool IsBuilding;
    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
        _buildingPlaces = new List<Building>();
        _buildingsUnderConstruction = new PriorityQueue<Building>(building =>
        {
            return building.numberOfBuilderBuilding == 0 ? float.PositiveInfinity : building.RessourcesNeeded.BuilderNeeded / (float)building.numberOfBuilderBuilding;
        });
        _drolleries = new List<Drollery>();
    }
    
    public void SetTextTransparency(Vector2 position, float distance)
    {
        foreach (var drollery in _drolleries)
        {
            var d = Vector2.Distance(position, drollery.transform.position);
            drollery.TextTransparency(Mathf.Pow(d/distance,2));
        }
    }

    public bool CanAddBuilding(Building build)
    {
        if (build.type == Building.BuildingType.Garden)
        {
            if (NumberOfGarden == 3)
                return false;
        }

        return NumberOfBuilders <= build.RessourcesNeeded.BuilderNeeded;
    }

    public void AddBuilding(Building build)
    {
        if (build.type == Building.BuildingType.Learn)
        {
            hasSchool = true;
        }
        
        _buildingPlaces.Add(build);
    }

    public void AddBuildingToBeBuilt(Building build)
    {
        if (build.type == Building.BuildingType.Garden)
        {
            if (NumberOfGarden <= 3)
                NumberOfGarden++;
            else
                return;
        }
        
        _buildingsUnderConstruction.Add(build);
    }

    public void AddBuildingBack(Building build)
    {
        _buildingsUnderConstruction.Add(build);
    }

    [CanBeNull]
    public Building WorkOnNextBuild()
    {
        if (_buildingsUnderConstruction.Count == 0)
            return null;        
        
        var build = _buildingsUnderConstruction.Peek();

        return build;
    }

    public void CheckConstruction(Building build)
    {
        if (build.numberOfBuilderBuilding == build.RessourcesNeeded.BuilderNeeded)
        {
            _buildingsUnderConstruction.Pop();
        }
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
                if (build.CanGetIn()&& build.Placed && (Vector2.Distance(position, build.transform.position) < distance || distance < 0))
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

        var numberFed = Mathf.Min(_drolleries.Count*3, RessourceManager.Instance.Letters);
        if (RessourceManager.Instance.Letters < _drolleries.Count*3) {
            var difference = _drolleries.Count*3 - RessourceManager.Instance.Letters;
            var copy = new List<Drollery>(_drolleries);
            for (int i = 0; i < difference; i++) {
                var rdmIndex = Random.Range(0, copy.Count);
                copy[rdmIndex].Die(true);
            }
        }

        RessourceManager.Instance.Letters -= numberFed * 3;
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
        if (drollery.currentJob == DrolleryJob.JobType.Enlumineuse)
            NumberOfBuilders++;
        
        _drolleries.Add(drollery);
    }

    public void RemoveDrollery(Drollery drollery)
    {
        if (drollery.currentJob == DrolleryJob.JobType.Enlumineuse)
            NumberOfBuilders--;
        
        _drolleries.Remove(drollery);
    }

    public float CurrentJobMult(Drollery drollery)
    {
        switch (drollery.currentJob)
        {
            case DrolleryJob.JobType.Glaneuse :
                return currentMultPagePicker;
            case DrolleryJob.JobType.Encreuse :
                return currentMultInkMakers;
            case DrolleryJob.JobType.Broyeuse :
                return currentMultPigmentCrusher;
            default:
                return 1;
        }
    }
}
