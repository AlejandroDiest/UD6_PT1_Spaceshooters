using UnityEngine;

public class MisilEnemyController : MonoBehaviour
{

    public float velocidad = 10f;
    public GameObject explosionPrefab;
   
    void Start()
    {

    }

    void Update()
    {

        transform.Translate(Vector3.down * velocidad * Time.deltaTime);


        Vector3 viewPortPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewPortPos.y < -1f)
        {
            Destroy(gameObject);
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("player"))
        {
            Debug.Log("Colisión con el jugador");
            NaveController nave = other.GetComponent<NaveController>();
            nave.quitarVida(1);
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else if (other.CompareTag("misil"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
        }

    }
}
