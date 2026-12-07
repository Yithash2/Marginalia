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
             size = WorldToGridIndex(new Vector2(Bound2.x,Bound2.y));
             _grid = new Node[size.x,size.y];
             for(int h = 0; h<size.x; h++)
             for (int w = 0; w < size.y; w++)
                 _grid[h, w] = new Node();
         }

         public bool PlaceObject(Building obj)
         {
             if (!InBound(obj.transform.position))
             {
                 return false;
             }
             
             var b = ValidObjectDirectPlacement(obj, out List<Node> used);

             if (b)
             {
                 foreach (Node n in used)
                 {
                     n.Blocked = true;
                 }
             }
             
             return b;

         }

         public bool ValidObjectDirectPlacement(Building obj, out List<Node> used)
         {
             used = new List<Node>();

             if (!InBound(obj.transform.position))
             {
                 return false;
             }
             
             var min = obj.BuildingCollider.bounds.min;
             var max = obj.BuildingCollider.bounds.max;

             var minIndex = WorldToGridIndex(min, true);
             var maxIndex = WorldToGridIndex(new Vector2(
                 max.x - 1f * SnapAmount,
                 max.y - 1f * SnapAmount
             ), true);
             
             
             for(int i = minIndex.x; i <= maxIndex.x; i++)
             for (int j = minIndex.y; j <= maxIndex.y; j++)
             {
                 if (_grid[i, j].Blocked){ //Si l'espace est occuper
                     used = new List<Node>();
                     return false;
                 }
                 
                used.Add(_grid[i, j]);
                 
             }

             return true;
         }

         public Vector2 GridToWorld(int i, int j)
         {
             var centerOfFirst = new Vector2(Bound1.x + SnapAmount / 2,Bound1.y + SnapAmount / 2);
             return centerOfFirst + new Vector2(i, j) * SnapAmount;
         }

         public Vector2Int WorldToGridIndex(Vector2 worldPos, bool correct = false)
         {
             int i = Mathf.Abs(Mathf.FloorToInt((worldPos.x - Bound1.x) / SnapAmount));
             int j = Mathf.Abs(Mathf.FloorToInt((worldPos.y - Bound1.y) / SnapAmount));

             if (correct)
             {
                 i = 0 > i ? 0 : i >= size.x ? size.x-1 : i;
                 j = 0 > j ? 0 : j >= size.y ? size.y-1 : j;
             }
             
             return new Vector2Int(i, j);
         }
         
         private bool InBound(Vector2 position)
         {
             return position.x > Bound1.x && position.x < Bound2.x && Bound1.y < position.y && Bound2.y > position.y;
         }

         private void OnValidate()
         {
            
             var rd = GetComponent<SpriteRenderer>(); Bound1 = rd.bounds.min;
             Bound2 = rd.bounds.max;
             
             size = WorldToGridIndex(new Vector2(Bound2.x,Bound2.y));
         }

         private void OnDrawGizmos()
         {
             if (_grid == null) return;
             
             for(int i = 0; i < size.x; i++)
             for (int j = 0; j < size.y; j++)
             {
                 Gizmos.color = _grid[i,j].Blocked ? Color.brown : Color.blue;
                 
                 Gizmos.DrawWireCube(GridToWorld(i,j), new Vector3(SnapAmount,SnapAmount,_grid[i,j].Blocked ? 1 : 0));
             }
         }
     }   
}

