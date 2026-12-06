using UnityEngine;

public class SpawnOnClick : MonoBehaviour
{
    [SerializeField] private GameObject _toSpawn;

    private bool _hasSpawned;
    void Update()
    {
        if (InputManager.Instance.LeftClick && !_hasSpawned)
        {
            _hasSpawned = true;
            var go = Instantiate(_toSpawn, transform.position, _toSpawn.transform.rotation);
        }
        else if(!InputManager.Instance.LeftClick)
        {
            _hasSpawned = false; 
        }
    }
}
