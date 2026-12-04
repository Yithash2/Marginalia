using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Numerics;
using Placements;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

    public class PlacementManager : MonoBehaviour
    {
        
        public static PlacementManager Instance{
            get;
            protected set;
        }
        
        public LayerMask layerGrid;
       

        public Building CurrentObjectInHand;
        

        private void Update()
        {
            if (!GameManager.Instance.IsBuilding) return;
            if (CurrentObjectInHand == null) return;

            var center = Camera.main.ScreenToWorldPoint(InputManager.Instance.MousePos);
            center.z = 0;
            var col = Physics2D.OverlapPoint(center, layerGrid.value);
            if(col)
            {
                var grid = col.GetComponent<PlacementGrid>();
                var indexs = grid.WorldToGridIndex(center);
                var gridCoord = grid.GridToWorld(indexs.x, indexs.y);
                CurrentObjectInHand.transform.position = new Vector3(gridCoord.x, gridCoord.y);
                bool b = grid.ValidObjectDirectPlacement(CurrentObjectInHand, out var _); 
                if (!b)
                {
                    CurrentObjectInHand.transform.position = new Vector3(gridCoord.x, gridCoord.y);
                    CurrentObjectInHand.InvalidPlacement(true);
                }
                else
                {
                    CurrentObjectInHand.InvalidPlacement(false);
                    
                    CurrentObjectInHand.CanBePlaced(true);
                    CurrentObjectInHand.transform.position = new Vector3(gridCoord.x, gridCoord.y);
                    //print(GameManager.Instance.CanAddBuilding(CurrentObjectInHand));
                    if (InputManager.Instance.LeftClick && GameManager.Instance.CanAddBuilding(CurrentObjectInHand))
                    {
                        CurrentObjectInHand.CanBePlaced(false);
                        CurrentObjectInHand.Place(grid);
                        GameManager.Instance.IsBuilding = false;
                        CurrentObjectInHand = null;
                    } 
                }
                    
            }
            else
            {
                CurrentObjectInHand.transform.position = center;
                CurrentObjectInHand.InvalidPlacement(true);
            }
            
            
            if (InputManager.Instance.RightClick)
            {
                Destroy(CurrentObjectInHand.gameObject);
                CurrentObjectInHand = null;
                GameManager.Instance.IsBuilding = false;
            }
        }

        private void Awake()
        {
            if (Instance != this && Instance !=  null)
            {
                DestroyImmediate(this.gameObject);
            }

            Instance = this;
        }
    }
