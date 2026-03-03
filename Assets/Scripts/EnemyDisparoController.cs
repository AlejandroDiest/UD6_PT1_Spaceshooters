using UnityEngine;
using System.Collections;
public class EnemyDisparoController : MonoBehaviour
{

    public GameObject explosionPrefab;
    public GameObject misilEnemyPrefab;
    public Transform firePoint;
    [Header("Power UP")]
    public GameObject powerUpPrefab;
    public float powerUpChance = 0.2f;
    public float fireInterval = 2f;
    public float cambioDireccionTime = 3f;
    public float velocidadVertical = 0.1f;
    public float velocidadHorizontal = 2f;
    private SpriteRenderer spriteRenderer;
    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(ShootRoutine());
        StartCoroutine(ZigZagRoutine());
    }

    // Update is called once per frame
    void Update()
    {

        //cuando el enemigo llega al final de la pantalla, que se destruya
         Vector3 viewportPos = cam.WorldToViewportPoint(transform.position);
        if (viewportPos.y < -1f)
        {
            ScoreManager.instance.RemoveScore(50);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("misil"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            if (Random.value < powerUpChance && powerUpPrefab != null)
            {
                Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
            }

            //sumamos puntos
            ScoreManager.instance.AddScore(150);



        }
    }

    IEnumerator ShootRoutine()
    {
        while (true)
        {
            Instantiate(misilEnemyPrefab, firePoint.position, Quaternion.identity);
            yield return new WaitForSeconds(fireInterval);
        }
    }

    IEnumerator ZigZagRoutine()
    {
        int direccion = 1; //1 derecha; -1 izquierda
        float timer;
        while (true)
        {

            direccion *= -1;
            timer = 0f;

            while (timer < cambioDireccionTime)
            {

                Vector3 minPantalla = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
                Vector3 maxPantalla = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

                float mitadAncho = spriteRenderer.bounds.extents.x;


                Vector3 movement = new Vector3(direccion * velocidadHorizontal, -velocidadVertical, 0);
                transform.position += movement * Time.deltaTime;

                if (transform.position.x <= minPantalla.x + mitadAncho)
                {
                    direccion = 1;
                }
                else if (transform.position.x >= maxPantalla.x - mitadAncho)
                {
                    direccion = -1;

                }
                /* Vector3 pos = transform.position;

                 pos.x = Mathf.Clamp(pos.x, minPantalla.x + mitadAncho, maxPantalla.x - mitadAncho
 );
                 transform.position = pos;*/

                timer += Time.deltaTime;

                yield return null;
            }


        }
    }
}
