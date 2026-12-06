using System;
using Placements;
using UnityEngine;

public abstract class Building : MonoBehaviour
{

    public SpriteRenderer renderer;
    public enum BuildingType
    {
        Sleep, Learn, Garden, Library, Miniature
    }
    public BuildingType type{
        get;
        protected set;
    }

    public void InvalidPlacement(bool value)
    {
        renderer.material.SetInt("_invalid", value ? 1 : 0);
    }

    public void CanBePlaced(bool value)
    {
        renderer.material.SetInt("_canBePlaced", value ? 1 : 0);
    }

    public int NumberOfMaxPlaces
    {
        get;
        protected set;
    } = -1;

    public int PlacesDisponible;

    public bool Placed{
        get;
        protected set;
    }

    public bool IsGettingPlaced { get; private set; }
    private float _completion;
    public int numberOfBuilderBuilding;
    
    public Resource RessourcesNeeded;
    public BoxCollider2D collider;

    public GameObject prefab;
    public float TimeToConstruct{
        get;
        protected set;
    }

    public bool HasAnAbility{
        get;
        protected set;
    }
    public virtual void Ability(){}
    
    public virtual void PlacedEffect(){}
    
    public void Place(PlacementGrid grid)
    {
        bool hasBeenPlaced = grid.PlaceObject(this);

        if (hasBeenPlaced)
        {
            IsGettingPlaced = true;
            RessourceManager.Instance.RemoveRessource(RessourcesNeeded.InkNeeded, RessourcesNeeded.PigmentNeeded);
            GameManager.Instance.AddBuildingToBeBuilt(this);
        }

    }
    
    private void Update()
    {
        if (IsGettingPlaced && numberOfBuilderBuilding > 0)
        {
            _completion += Time.deltaTime / ((-numberOfBuilderBuilding + RessourcesNeeded.BuilderNeeded)+ 1 );
            renderer.material.SetFloat("_avancement", _completion/TimeToConstruct);
            if (_completion >= TimeToConstruct)
            {
                IsGettingPlaced = false;
                Placed = true;
                GameManager.Instance.AddBuilding(this);
                renderer.material.SetInt("_placed", 1);
                PlacedEffect();
            }
            
           
        }
        
        if(Placed)
            Ability();
    }

    private void OnValidate()
    {
        collider = GetComponent<BoxCollider2D>();
    }

    public bool CanGetIn()
    {
        return NumberOfMaxPlaces <= 0 || PlacesDisponible < NumberOfMaxPlaces;
    }

    public bool CanWorkOnIt()
    {
        return numberOfBuilderBuilding < RessourcesNeeded.BuilderNeeded;
    }
}

[Serializable]
public struct Resource
{
    public int BuilderNeeded;
    public int InkNeeded;
    public int PigmentNeeded;

    public Resource(int builder, int ink, int pigment)
    {
        BuilderNeeded = builder;
        InkNeeded = ink;
        PigmentNeeded = pigment;
    }
}


