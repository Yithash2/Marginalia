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
        
        [SerializeField] private PlayerInput _inputActions;
        public Vector2 MousePos => _inputActions.actions["MousePos"].ReadValue<Vector2>();
        public LayerMask layerGrid;
        public bool Clicked { get; private set; }

        public Building CurrentObjectInHand;

        private void OnEnable()
        {
            _inputActions.actions["MouseClick"].started += context => Clicked = true;
            _inputActions.actions["MouseClick"].canceled += context => Clicked = false;
        }
        
        private void OnDisable()
        {
            if (_inputActions.actions != null)
            {
                _inputActions.actions["MouseClick"].started -= context => Clicked = true;
                _inputActions.actions["MouseClick"].canceled -= context => Clicked = false;
            }
        }
        

        public PlacementGrid grid;

        private void FixedUpdate()
        {
            if (CurrentObjectInHand == null) return;

            var center = Camera.main.ScreenToWorldPoint(MousePos);
            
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

                    if (Clicked && GameManager.Instance.CanAddBuilding(CurrentObjectInHand))
                    {
                        CurrentObjectInHand.Place();
                        GameManager.Instance.AddBuilding(CurrentObjectInHand);
                        CurrentObjectInHand = null;
                    } 
                }
                    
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
