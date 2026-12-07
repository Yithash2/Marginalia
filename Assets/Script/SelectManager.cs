using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectManager : MonoBehaviour
{
    public Drollery Selected { get; private set; }

    public LayerMask drolleryLayer;
    [SerializeField] private bool onlyFollow;

    private void Update()
    {
        var pos = Camera.main.ScreenToWorldPoint(InputManager.Instance.MousePos);
        pos.z = 0;
        transform.position = pos;
        
        if(onlyFollow) return;
        var eventData = new PointerEventData(UIManager.Instance.eventSystem);
        eventData.position = InputManager.Instance.MousePos;
        
        List<RaycastResult> results = new List<RaycastResult>();

        UIManager.Instance.graphicRaycaster.Raycast(eventData, results);
        
        GameManager.Instance.SetTextTransparency(transform.position, 5, Selected);
        
        
        
        if (GameManager.Instance.IsBuilding) return;

        if(results.Count != 0)
            return;
        
        if (InputManager.Instance.LeftClick)
        {
            var result = Physics2D.OverlapCircle(transform.position, 0.05f, drolleryLayer.value);
            
            if (result)
            {
                var drollery = result.GetComponent<Drollery>();
                
                if (Selected)
                {
                    Selected.OnDeselect();
                    Selected.IsPicked = false;
                    UIManager.Instance.OnDrolleryDeselect();
                }

                Selected = drollery;
                Selected.OnSelect();
                UIManager.Instance.OnNewDrollerySelected(Selected);

            }
            else
            {
                if (Selected)
                {
                    Selected.OnDeselect();
                    Selected.IsPicked = false;
                    Selected = null;
                    UIManager.Instance.OnDrolleryDeselect();
                }
                
            }
        }
        else if(InputManager.Instance.Drag && Selected && Vector2.Distance(Selected.transform.position, transform.position) <= 5 && Selected.IsPickable())
        {
            Selected.IsPicked = true;
            Selected.transform.position = transform.position;
        }
        else if(Selected)
        {
            Selected.IsPicked = false;
        }
    }
}
