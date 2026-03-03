using UnityEngine;

public class MisilController : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 15f;
    
    private Camera cam;
    
    void Start()
    {
        cam = Camera.main;
    }
    
    void Update()
    {
        transform.Translate(Vector3.up * velocidad * Time.deltaTime);
        
        Vector3 viewportPos = cam.WorldToViewportPoint(transform.position);
        
        if (viewportPos.y > 1.1f)
        {
            Destroy(gameObject);
        }
    }
}