using System;
using UnityEngine;

public class MouseController : MonoBehaviour
{

    [SerializeField] private Transform target;
    // Update is called once per frame
    private void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, target.position, 0.5f * Time.deltaTime);
    }
}
