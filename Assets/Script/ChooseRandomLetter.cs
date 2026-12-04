using UnityEngine;

public class ChooseRandomLetter : MonoBehaviour
{
    [SerializeField] private Sprite[] letters;

    [SerializeField] private SpriteRenderer renderer;
    
    void Start()
    {
        renderer.sprite = letters[Random.Range(0, letters.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
