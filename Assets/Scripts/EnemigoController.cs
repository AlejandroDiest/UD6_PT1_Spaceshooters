using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class EnemigoController : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 3f;
    [Header("Explosión")]
    public GameObject explosionPrefab;
    
    [Header("Power UP")]
    public GameObject powerUpPrefab;
    public float powerUpChance = 0.2f;
    private Camera cam;
    
    void Start()
    {
        cam = Camera.main;
    }
    
    void Update()
    {
        transform.Translate(Vector3.down * velocidad * Time.deltaTime);
        
        Vector3 viewportPos = cam.WorldToViewportPoint(transform.position);
        
        if (viewportPos.y < -0.1f)
        {
            ScoreManager.instance.RemoveScore(10);
            Destroy(gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("misil"))
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            if (Random.value < powerUpChance && powerUpPrefab != null)
            {
                Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
            }
            ScoreManager.instance.AddScore(10);
            Destroy(collision.gameObject);
            
            Destroy(gameObject);
            
            Debug.Log("Enemigo destruido!");
        }
        
    }
}