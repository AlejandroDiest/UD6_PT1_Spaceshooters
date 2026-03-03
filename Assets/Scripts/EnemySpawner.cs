using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuración del Spawner")]
    public GameObject enemyPrefab;
    public GameObject enemyDisparoPrefab;
    public float interval = 2f; 
    
    private Camera cam;
    private float limiteXMin;
    private float limiteXMax;
    
    void Start()
    {
        cam = Camera.main;
        CalcularLimites();
        
        InvokeRepeating("SpawnEnemy", 1f, interval);
    }
    
    void CalcularLimites()
    {
        Vector3 bordeIzquierdo = cam.ViewportToWorldPoint(new Vector3(0, 0.5f, transform.position.z - cam.transform.position.z));
        Vector3 bordeDerecho = cam.ViewportToWorldPoint(new Vector3(1, 0.5f, transform.position.z - cam.transform.position.z));
        
        limiteXMin = bordeIzquierdo.x + 1f; 
        limiteXMax = bordeDerecho.x - 1f;
    }
    
    void SpawnEnemy()
    {
        float randomX = Random.Range(limiteXMin, limiteXMax);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0);
        
        int random = Random.Range(0, 2);

            if (random == 0)
            {
                Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                Instantiate(enemyDisparoPrefab, spawnPosition, Quaternion.identity);
            }

    }
}