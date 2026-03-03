using UnityEngine;
using System.Collections;

public class AnimacionController : MonoBehaviour
{
    public float distanciaMovimiento = 3f; 
    public float velocidadHorizontal = 2f;
    public bool empezarHaciaDerecha = true;
    public float tiempoEsperaEnCentro = 1f;
    
    private Vector3 posicionOriginal;
    private Vector3 posicionObjetivo;

    void Start()
    {
        posicionOriginal = transform.position;
        
        if (empezarHaciaDerecha)
        {
            posicionObjetivo = posicionOriginal + Vector3.right * distanciaMovimiento;
        }
        else
        {
            posicionObjetivo = posicionOriginal + Vector3.left * distanciaMovimiento;
        }
        
        StartCoroutine(MovimientoLateral());
    }

    IEnumerator MovimientoLateral()
    {
        while (true)
        {
            while (Vector3.Distance(transform.position, posicionObjetivo) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    posicionObjetivo,
                    velocidadHorizontal * Time.deltaTime
                );
                yield return null;
            }
            
            transform.position = posicionObjetivo;
            while (Vector3.Distance(transform.position, posicionOriginal) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    posicionOriginal,
                    velocidadHorizontal * Time.deltaTime
                );
                yield return null;
            }
            
            transform.position = posicionOriginal;
            yield return new WaitForSeconds(tiempoEsperaEnCentro);
        }
    }
}