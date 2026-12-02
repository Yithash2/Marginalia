using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private CinemachineCamera main;
    private CinemachineConfiner2D confiner2D;

    private float maxZoom;

    private void OnValidate()
    {
        main = GetComponent<CinemachineCamera>();
        confiner2D = GetComponent<CinemachineConfiner2D>();
    }

    private void Start()
    {
        main = main = GetComponent<CinemachineCamera>();
        confiner2D = GetComponent<CinemachineConfiner2D>();

        maxZoom = main.Lens.OrthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.Instance.Scroll != 0)
        {
            main.Lens.OrthographicSize -= InputManager.Instance.Scroll;
            main.Lens.OrthographicSize = Mathf.Clamp(main.Lens.OrthographicSize, 1, maxZoom);
            var mousePos = main.Target.TrackingTarget.position;
            mousePos.z = -10;
            transform.position = Vector3.Lerp(transform.position, mousePos, 0.85f);
            confiner2D.InvalidateBoundingShapeCache();
            confiner2D.InvalidateLensCache();
        }
        
    }
}
