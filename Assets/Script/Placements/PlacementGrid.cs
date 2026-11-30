using System;
using UnityEngine;
using Random = UnityEngine.Random;


namespace Placements
{
    using System.Collections.Generic;
     public class PlacementGrid : MonoBehaviour
     {
         [Range(0.1f, 2f)] public float SnapAmount = 0.5f;
         public Vector2 Bound1;
         public Vector2 Bound2;
         private Vector2Int size;

         [SerializeField]private Node[,] _grid;

         private void Awake()
         {
             size = WorldToGridIndex(new Vector3(Bound2.x,0,Bound2.y));
             _grid = new Node[size.x,size.y];
             for(int h = 0; h<size.x; h++)
             for(int w = 0; w<size.y; w++)
                 _grid[h,w] = new Node();
         }

         public bool PlaceObject(Building obj)
         {
             if (!InBound(obj.transform.position))
             {
                 return false;
             }
             
             return ValidObjectDirectPlacement(obj);

         }

         public bool ValidObjectDirectPlacement(Building obj)
         {
             
             var min = obj.Collider.bounds.min;
             var max = obj.Collider.bounds.max;

             var minIndex = WorldToGridIndex(min, true);
             var maxIndex = WorldToGridIndex(new Vector3(
                 max.x - 1f * SnapAmount,
                 max.y,
                 max.z - 1f * SnapAmount
             ), true);
             
             
             for(int i = minIndex.x; i <= maxIndex.x; i++)
             for (int j = minIndex.y; j <= maxIndex.y; j++)
             {
                 
                 if (_grid[i, j].Blocked && !_grid[i,j].Blocked){ //Si l'espace est occuper
                     return false;
                 }
             }

             return true;
         }

         public Vector2 GridToWorld(int i, int j)
         {
             var centerOfFirst = new Vector2(Bound1.x + SnapAmount / 2,Bound1.y + SnapAmount / 2);
             return centerOfFirst + new Vector2(i, j) * SnapAmount;
         }

         public Vector2Int WorldToGridIndex(Vector3 worldPos, bool correct = false)
         {
             int i = Mathf.Abs(Mathf.FloorToInt((worldPos.x - Bound1.x) / SnapAmount));
             int j = Mathf.Abs(Mathf.FloorToInt((worldPos.z - Bound1.y) / SnapAmount));

             if (correct)
             {
                 i = 0 > i ? 0 : i >= size.x ? size.x-1 : i;
                 j = 0 > j ? 0 : j >= size.y ? size.y-1 : j;
             }
             
             return new Vector2Int(i, j);
         }
         
         private bool InBound(Vector3 position)
         {
             return Bound1.x < position.x && Bound2.x > position.x && Bound1.y < position.z && Bound2.y > position.z;
         }
         
     }   
}

