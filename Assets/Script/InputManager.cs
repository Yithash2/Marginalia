using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class InputManager : MonoBehaviour
{
    public static InputManager Instance{
        get;
        protected set;
    }
    
    [SerializeField] private PlayerInput _inputActions;
    public Vector2 MousePos => _inputActions.actions["MousePos"].ReadValue<Vector2>();
    public bool Clicked { get; private set; }
    private float _clickCounter = 0;
    public bool Drag { get; private set; }

    public float Scroll => _inputActions.actions["Scroll"].ReadValue<float>();
    private void OnEnable()
    {
        _inputActions.actions["MouseClick"].started += context => { Clicked = true;
            _clickCounter = 0;
        };
        _inputActions.actions["MouseClick"].performed += context => { Drag = true;};
        _inputActions.actions["MouseClick"].canceled += context => { Drag = false;};
    }
    
    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
    }

    private void Update()
    {
        if (_clickCounter < 0.001)
        {
            _clickCounter += Time.deltaTime;
        }
        else
        {
            Clicked = false;
        }
    }

    private void OnDisable()
    {
        if (_inputActions.actions != null)
        {
            // ReSharper disable once EventUnsubscriptionViaAnonymousDelegate
            _inputActions.actions["MouseClick"].started -= context => { Clicked = true;
                _clickCounter = 0;
            };
            // ReSharper disable once EventUnsubscriptionViaAnonymousDelegate
            _inputActions.actions["MouseClick"].performed -= context => { Drag = context.performed;};
            
            _inputActions.actions["MouseClick"].canceled -= context => { Drag = false;};
        }
    }
}
