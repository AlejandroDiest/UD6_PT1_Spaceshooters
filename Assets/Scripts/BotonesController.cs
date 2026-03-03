using UnityEngine;
using UnityEngine.EventSystems;

public class BotonesController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Referencias")]
    public NaveController nave;
    
    [Header("Dirección del botón")]
    public float direccionX;
    public float direccionY;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        nave.SetMovimiento(direccionX, direccionY);
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        nave.PararMovimiento();
    }
}