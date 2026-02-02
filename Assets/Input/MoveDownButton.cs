using UnityEngine;
using UnityEngine.EventSystems;

public class MoveDownButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    
    public static bool isHolding { get; private set; }

    public void OnPointerDown(PointerEventData eventData) => isHolding = true;
    public void OnPointerUp(PointerEventData eventData) => isHolding = false;

    void Update()
    {
        if (isHolding )
        {
          
        }
    }
}