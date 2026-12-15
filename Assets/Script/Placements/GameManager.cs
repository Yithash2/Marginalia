using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;
using Script.Banks;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    #region Components

    [field:SerializeField] public PlacementManager PlacementManager { get; private set; }
    [field:SerializeField] public SelectManager SelectManager { get; private set; }
    [field:SerializeField] public TimeManager TimeManager { get; private set; }
    [field:SerializeField] public RessourceManager RessourceManager { get; private set; }

    #endregion
    
    public static GameManager Instance { get; protected set; }

    [SerializeField] private int WinScene;
    [SerializeField] private int LoseScene;
    
    private List<Building> _buildingPlaces;
    private PriorityQueue<Building> _buildingsUnderConstruction;
    public int NumberOfGarden { get; private set; }

    private List<Drollery> _drolleries;
    public int NumberOfBuilders;

    [ReadOnly]
    public float currentMultPagePicker = 1;
    [ReadOnly]
    public float currentMultInkMakers = 1;
    [ReadOnly]
    public float currentMultPigmentCrusher = 1;

    public bool hasSchool;
    
    [SerializeField] private GameObject _drolleryPrefab;
    public float Avancement { get; private set; }

    public Bank TheAmazingDrolleryBank;
    public DrolleryStat GlobalStatistics;

    [SerializeField] private SpriteRenderer circleMaterial;
    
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
            return building.numberOfBuilderBuilding == 0 ? float.PositiveInfinity : building.RessourcesNeeded.builderNeeded / (float)building.numberOfBuilderBuilding;
        });
        _drolleries = new List<Drollery>();
    }
    
    public void SetTextTransparency(Vector2 position, float distance, Drollery selected)
    {
        foreach (var drollery in _drolleries)
        {
            if (selected == drollery)
            {
                drollery.TextTransparency(0);
            }
            else
            {
                var d = Vector2.Distance(position, drollery.transform.position);
                drollery.TextTransparency(Mathf.Pow(d/distance,2));
            }
            
        }
    }

    public bool CanAddBuilding(Building build)
    {
        if (build.Type == Building.BuildingType.Garden)
        {
            if (NumberOfGarden == 3)
                return false;
        }

        return NumberOfBuilders >= build.RessourcesNeeded.builderNeeded;
    }

    public void AddBuilding(Building build)
    {
        if (build.Type == Building.BuildingType.Learn)
        {
            hasSchool = true;
        }
        
        _buildingPlaces.Add(build);
    }

    public void AddBuildingToBeBuilt(Building build)
    {
        if (build.Type == Building.BuildingType.Garden)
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
    public Building TryWorkOnNextBuild()
    {
        if (_buildingsUnderConstruction.Count == 0)
            return null;        
        
        var build = _buildingsUnderConstruction.Peek();

        return build;
    }

    public void CheckConstruction(Building build)
    {
        if (build.numberOfBuilderBuilding == build.RessourcesNeeded.builderNeeded)
        {
            _buildingsUnderConstruction.Pop();
        }
    }
    
    public void AddAvancement(float value)
    {
        if(_isWinning) return;
        
        value = value < 0 ? 0 : (value > 100) ? 100 : value;

        if (Avancement >= 100)
        {
            Avancement = 100;
            StartCoroutine(OnWin());
        }
        else
        {
            Avancement += value;
        }
        
        circleMaterial.material.SetFloat("_progression", Avancement/100);
    }

    private bool _isWinning;
    private IEnumerator OnWin()
    {
        for (float t = 0; t <= 2f; t += Time.deltaTime)
        {
            yield return 0;
        }
        SceneManager.LoadScene(WinScene);
    }
    
    private IEnumerator OnLose()
    {
        for (float t = 0; t <= 1f; t += Time.deltaTime)
        {
            yield return new WaitForEndOfFrame();

            yield return 0;
        }
        SceneManager.LoadScene(LoseScene);
    }

    public void RemoveAvancement(float value)
    {
        if(_isWinning) return;
        
        value = value < 0 ? 0 : (value > 100) ? 100 : value;

        if (Avancement <= 0)
        {
            Avancement = 0;
        }
        else
        {
            Avancement -= value;
        }
        circleMaterial.material.SetFloat("_progression", Avancement/100);
    }

    [CanBeNull]
    public Building TryFindBuilding(Building.BuildingType type)
    {
        foreach (var build in _buildingPlaces)
        {
            if (build.Type == type)
            {
                if (build.CanGetIn() && build.Placed)
                {
                    return build;
                }
            }
        }

        return null;
    }

    public void MakeMostOrAllDrolleryEat()
    {
        var numberFed = Mathf.Min(_drolleries.Count*3, RessourceManager.Letters);
        if (RessourceManager.Letters < _drolleries.Count*3) {
            var difference = _drolleries.Count*3 - RessourceManager.Letters;
            var copy = new List<Drollery>(_drolleries);
            for (int i = 0; i < difference; i++) {
                var rdmIndex = Random.Range(0, copy.Count);
                copy[rdmIndex].Die(true);
            }
        }

        RessourceManager.Letters -= numberFed;

        foreach (var drollery in _drolleries)
        {
            drollery.PlayEating();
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
        if (drollery.currentJob == DrolleryJob.JobType.Enlumineuse)
            NumberOfBuilders++;
        
        _drolleries.Add(drollery);
    }

    public void UpdateRole(DrolleryJob.JobType oldJob, DrolleryJob.JobType newJob)
    {
        if (oldJob == DrolleryJob.JobType.Enlumineuse && newJob != DrolleryJob.JobType.Enlumineuse)
        {
            NumberOfBuilders--;
        }else if (newJob == DrolleryJob.JobType.Enlumineuse && oldJob != DrolleryJob.JobType.Enlumineuse)
        {
            NumberOfBuilders++;
        }
    }

    public void RemoveDrollery(Drollery drollery)
    {
        if (drollery.currentJob == DrolleryJob.JobType.Enlumineuse)
            NumberOfBuilders--;
        
        _drolleries.Remove(drollery);

        if (_drolleries.Count == 0)
        {
            StartCoroutine(OnLose());
        }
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

    public bool HasSchoolAvailable()
    {
        if (!hasSchool) return false;
        
        foreach (var build in _buildingPlaces)
        {
            if (build.Type == Building.BuildingType.Learn)
            {
                if (build.CanGetIn()) return true;
            }
        }

        return false;
    }

    public int DrolleryCount => _drolleries.Count;
}
