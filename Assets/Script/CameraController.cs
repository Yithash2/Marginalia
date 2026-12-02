using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private CinemachineCamera main;

    private float maxZoom;

    private void OnValidate()
    {
        main = GetComponent<CinemachineCamera>();
    }

    private void Start()
    {
        main = main = GetComponent<CinemachineCamera>();

        maxZoom = main.Lens.OrthographicSize;
    }

    // Update is called once per frame
    void Update()
    {

        main.Lens.OrthographicSize -= InputManager.Instance.Scroll;
        main.Lens.OrthographicSize = Mathf.Clamp(main.Lens.OrthographicSize, 1, maxZoom);
    }
}
