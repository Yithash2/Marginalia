using System.Collections;
using UnityEngine;

public class Hoverable : MonoBehaviour
{
    private bool _isHovered = false;

    [SerializeField] private string name;
    [SerializeField, TextArea] private string description;

    public void IsHovered()
    {
        if(_isHovered)
            StopAllCoroutines();
        else
        {
            _isHovered = true;
            StartCoroutine(IsHoveredForSecond(0.4f));
        }
    }

    public void NotHovered()
    {
        _isHovered = false;
        StopAllCoroutines();
        UIManager.Instance.DisableHoverText();
    }

    private IEnumerator IsHoveredForSecond(float second)
    {
        yield return new WaitForSecondsRealtime(second);
        UIManager.Instance.SetHoverText(name, description);
    }
}
