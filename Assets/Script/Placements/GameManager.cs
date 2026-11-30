using System;
using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; protected set; }

    private List<Building> _buildingPlaces;
    public int NumberOfGarden { get; private set; }

    public float Avancement { get; private set; }

    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
        _buildingPlaces = new List<Building>();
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
}
