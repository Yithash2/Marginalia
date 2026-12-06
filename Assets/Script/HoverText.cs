using System;
using TMPro;
using UnityEngine;

public class HoverText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI NameTMP;
    [SerializeField] private TextMeshProUGUI DescriptionTMP;

    [SerializeField] private RectTransform rectTransform;

    [SerializeField] private GameObject panel;

    [SerializeField] private Camera cam;

    public bool IsActive => panel.activeSelf;
    
    public void Active(string name, string text)
    {
        panel.SetActive(true);
        NameTMP.text = name;
        DescriptionTMP.text = text;
        Vector2 size = new Vector2(NameTMP.preferredWidth + 20,
            DescriptionTMP.preferredHeight + NameTMP.preferredHeight + 20);
        rectTransform.sizeDelta = size;
    }

    public void Disable()
    {
        panel.SetActive(false);
    }

    private void Update()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,
            InputManager.Instance.MousePos, cam, out Vector2 localPoint);
        transform.localPosition = localPoint;
    }
}
