using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    [Header("Configuración")]
    public float tiempoDestruccion = 0.5f; 
    
    void Start()
    {
        Destroy(gameObject, tiempoDestruccion);
    }
}