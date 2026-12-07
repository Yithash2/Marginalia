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
    public bool LeftClick { get; private set; }
    public bool RightClick { get; private set; }
    private float _leftClickCounter = 0;
    private float _rightClickCounter = 0;

    private bool _drag;
    public bool Drag { get; private set; }

    public float Scroll => _inputActions.actions["Scroll"].ReadValue<float>();
    private void OnEnable()
    {
        _inputActions.actions["MouseClick"].started += context => { LeftClick = true;
            _leftClickCounter = 0;
        };
        _inputActions.actions["MouseClick"].performed += context => { _drag = true;};
        _inputActions.actions["MouseClick"].canceled += context => { _drag = false;
            Drag = false;
        };
        
        _inputActions.actions["RightClick"].started += context => { RightClick = true;
            _rightClickCounter = 0;
        };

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
        if (_leftClickCounter < 0.001)
        {
            _leftClickCounter += Time.unscaledDeltaTime;
        }
        else
        {
            LeftClick = false;
            if (_drag)
            {
                Drag = true;
            }
        }
        
        if (_rightClickCounter < 0.001)
        {
            _rightClickCounter += Time.unscaledDeltaTime;
        }
        else
        {
            RightClick = false;
        }
    }

    private void OnDisable()
    {
        if (_inputActions.actions != null)
        {
            // ReSharper disable once EventUnsubscriptionViaAnonymousDelegate
            _inputActions.actions["MouseClick"].started -= context => { LeftClick = true;
                _leftClickCounter = 0;
            };
            // ReSharper disable once EventUnsubscriptionViaAnonymousDelegate
            _inputActions.actions["MouseClick"].performed -= context => { _drag = true;};
            
            // ReSharper disable once EventUnsubscriptionViaAnonymousDelegate
            
            _inputActions.actions["MouseClick"].canceled -= context => { _drag = false;
                Drag = false;
            };;
            
            // ReSharper disable once EventUnsubscriptionViaAnonymousDelegate
            
            _inputActions.actions["RightClick"].started -= context => { RightClick = true;
                _rightClickCounter = 0;
            };
        }
    }
}
