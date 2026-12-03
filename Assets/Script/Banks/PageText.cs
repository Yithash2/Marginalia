using UnityEngine;

[CreateAssetMenu(fileName = "Page", menuName = "PageText", order = 0)]
public class PageText : ScriptableObject
{
    [TextArea(3, 10)] public string paragraph1;
    [TextArea(3, 10)] public string paragraph2;
    
}
