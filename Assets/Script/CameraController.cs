using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{

    private CinemachineCamera main;
    private CinemachineConfiner2D confiner2D;
    private CinemachinePositionComposer composer2D;

    private Vector3 mousePos;
    private float maxZoom;

    private void OnValidate()
    {
        main = GetComponent<CinemachineCamera>();
        confiner2D = GetComponent<CinemachineConfiner2D>();
        composer2D = GetComponent<CinemachinePositionComposer>();
    }

    private void Start()
    {
        main = main = GetComponent<CinemachineCamera>();
        confiner2D = GetComponent<CinemachineConfiner2D>();
        composer2D = GetComponent<CinemachinePositionComposer>();
        

        maxZoom = main.Lens.OrthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        if (MouseIsInScreen())
        {
            mousePos = InputManager.Instance.MousePos;
        }
        else
        {
            mousePos = Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
        }
        
        var eventData = new PointerEventData(UIManager.Instance.eventSystem);
        eventData.position = mousePos;
        
        List<RaycastResult> results = new List<RaycastResult>();
        UIManager.Instance.graphicRaycaster.Raycast(eventData, results);

        composer2D.enabled = results.Count == 0;
        
        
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

    private bool MouseIsInScreen()
    {
        var viewportPoint = Camera.main.ScreenToViewportPoint(InputManager.Instance.MousePos);

        return viewportPoint.x >= 0 && viewportPoint.y >= 0 && viewportPoint.x <= 1 && viewportPoint.y <= 1;
    }
}
