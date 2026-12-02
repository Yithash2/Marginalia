using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform bound1;
    [SerializeField] private Transform bound2;

    private Camera main;

    private float maxZoom;

    private void OnValidate()
    {
        main = Camera.main;
    }

    private void Start()
    {
        main = Camera.main;
        maxZoom = main.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        var mousePosInViewport = Camera.main.ScreenToViewportPoint(InputManager.Instance.MousePos);
        var mousePos = Camera.main.ScreenToWorldPoint(InputManager.Instance.MousePos); ;
        mousePos.z = -10;
        if ((mousePosInViewport.x <= 0.05 || mousePosInViewport.x >= 0.95) && (main.ViewportToWorldPoint(new Vector3(0,0,0)).x >= bound1.position.x && main.ViewportToWorldPoint(new Vector3(1,1,0)).x <= bound2.position.x))
        {
            var offset = (mousePos-transform.position).normalized * 6;
            transform.position = Vector3.Lerp(transform.position, transform.position + offset, 0.0125f);
        }

        var halfSizeY = (main.ViewportToWorldPoint(new Vector2(0.5f, 0.5f)) - main.ViewportToWorldPoint(new Vector2(0.5f,0))).magnitude;

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, bound1.position.x + main.orthographicSize/2, bound2.position.x - main.orthographicSize/2),
            Mathf.Clamp(transform.position.y, bound1.position.y - halfSizeY, bound2.position.y + halfSizeY),
            transform.position.z);

        main.orthographicSize -= InputManager.Instance.Scroll;
        main.orthographicSize = Mathf.Clamp(main.orthographicSize, 1, maxZoom);
    }
}
