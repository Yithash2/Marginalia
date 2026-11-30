using System;
using UnityEngine;

public abstract class Building : MonoBehaviour
{
    public enum BuildingType
    {
        Sleep, Learn, Garden, Library, Miniature
    }
    public BuildingType type{
        get;
        protected set;
    }
    
    public int NumberOfPlacesMax{
        get;
        protected set;
    }
    
    public int PlacesDisponible{
        get;
        set;
    }

    public bool Placed{
        get;
        protected set;
    }
    public Resource RessourcesNeeded{
        get;
        protected set;
    }

    public BoxCollider2D collider;
    
    public float TimeToConstruct{
        get;
        protected set;
    }

    public bool HasAnAbility{
        get;
        protected set;
    }
    public virtual void Ability(){}
    
    public void Place()
    {
        bool hasBeenPlaced = PlacementManager.Instance.grid.PlaceObject(this);
        
        if (hasBeenPlaced)
            Placed = true;
    }
    
    private void Update()
    {
        Ability();
    }

    private void OnValidate()
    {
        collider = GetComponent<BoxCollider2D>();
    }
}

public struct Resource
{
    public int ConstructorNeeded;
    public int InkNeeded;
    public int PigmentNeeded;

    public Resource(int constructor, int ink, int pigment)
    {
        ConstructorNeeded = constructor;
        InkNeeded = ink;
        PigmentNeeded = pigment;
    }
}


