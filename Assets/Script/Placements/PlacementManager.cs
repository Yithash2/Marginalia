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

        
        public PlacementGrid grid;

        private void Update()
        {
            if (!GameManager.Instance.IsBuilding) return;
            if (CurrentObjectInHand == null) return;

            var center = Camera.main.ScreenToWorldPoint(InputManager.Instance.MousePos);
            center.z = 0;
            
            if(Physics2D.OverlapPoint(center, layerGrid.value))
            {
                var indexs = grid.WorldToGridIndex(center);
                var gridCoord = grid.GridToWorld(indexs.x, indexs.y);
                CurrentObjectInHand.transform.position = new Vector3(gridCoord.x, gridCoord.y);
                bool b = grid.ValidObjectDirectPlacement(CurrentObjectInHand); 
                
                if (!b)
                {
                    CurrentObjectInHand.transform.position = new Vector3(gridCoord.x, gridCoord.y);
                    //Dire que c'est pas possible de poser
                }
                else
                {
                    CurrentObjectInHand.transform.position = new Vector3(gridCoord.x, gridCoord.y);

                    if (InputManager.Instance.Clicked && GameManager.Instance.CanAddBuilding(CurrentObjectInHand))
                    {
                        print("BBBBBBBBBBBBBBBBBB");
                        CurrentObjectInHand.Place();
                        print(CurrentObjectInHand.type);
                        GameManager.Instance.IsBuilding = false;
                        CurrentObjectInHand = null;
                    } 
                }
                    
            }
            else
            {
                CurrentObjectInHand.transform.position = center;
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
