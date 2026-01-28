using UnityEngine;

public partial class NaveController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 10f;
    public float limiteX = 8.5f; 

    void Update()
    {
        MoverNave();
    }

    void MoverNave()
    {
        float movimientoH = 0f;

        movimientoH = Input.GetAxis("Horizontal");

        if (Input.GetMouseButton(0)) 
        {
            Vector3 posicionToque = Input.mousePosition;
            if (posicionToque.x < Screen.width / 2) {
                movimientoH = -1f;
            } 
            else {
                movimientoH = 1f;
            }
        }

        transform.Translate(Vector3.right * movimientoH * velocidad * Time.deltaTime);

        float xLimitado = Mathf.Clamp(transform.position.x, -limiteX, limiteX);
        transform.position = new Vector3(xLimitado, transform.position.y, transform.position.z);
    }
}