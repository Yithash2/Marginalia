using System;
using Placements;
using UnityEngine;

public abstract class Building : MonoBehaviour
{

    [field:SerializeField] public SpriteRenderer Renderer { get; private set; }
    public enum BuildingType
    {
        Sleep, Learn, Garden, Library, Miniature
    }
    public BuildingType Type{
        get;
        protected set;
    }

    public void InvalidPlacement(bool value)
    {
        Renderer.material.SetInt("_invalid", value ? 1 : 0);
    }

    public void CanBePlaced(bool value)
    {
        Renderer.material.SetInt("_canBePlaced", value ? 1 : 0);
    }

    public int NumberOfMaxPlaces
    {
        get;
        protected set;
    } = -1;

    public int placesOccuper;

    public bool Placed{
        get;
        protected set;
    }

    public bool IsGettingPlaced { get; private set; }
    private float _completion;
    public int numberOfBuilderBuilding;
    
    [field:SerializeField] public Resource RessourcesNeeded { get; protected set; }
    [field:SerializeField] public BoxCollider2D BuildingCollider { get; protected set; }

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
            GameManager.Instance.RessourceManager.RemoveRessource(RessourcesNeeded.inkNeeded, RessourcesNeeded.pigmentNeeded);
            GameManager.Instance.AddBuildingToBeBuilt(this);
        }

    }
    
    private void Update()
    {
        if (IsGettingPlaced && numberOfBuilderBuilding > 0)
        {
            _completion += Time.deltaTime / ((-numberOfBuilderBuilding + RessourcesNeeded.builderNeeded)+ 1 );
            Renderer.material.SetFloat("_avancement", _completion/TimeToConstruct);
            if (_completion >= TimeToConstruct)
            {
                IsGettingPlaced = false;
                Placed = true;
                GameManager.Instance.AddBuilding(this);
                Renderer.material.SetInt("_placed", 1);
                PlacedEffect();
            }
            
           
        }
        
        if(Placed)
            Ability();
    }

    private void OnValidate()
    {
        BuildingCollider = GetComponent<BoxCollider2D>();
    }

    public bool CanGetIn()
    {
        return NumberOfMaxPlaces <= 0 || placesOccuper < NumberOfMaxPlaces;
    }

    public bool CanWorkOnIt()
    {
        return numberOfBuilderBuilding < RessourcesNeeded.builderNeeded;
    }
}

[Serializable]
public struct Resource
{
    public int builderNeeded;
    public int inkNeeded;
    public int pigmentNeeded;

    public Resource(int builder, int ink, int pigment)
    {
        builderNeeded = builder;
        inkNeeded = ink;
        pigmentNeeded = pigment;
    }
}


