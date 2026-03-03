
using UnityEngine;

public class PowerUpDoubleShotController : MonoBehaviour
{
    public float velocidad = 3f; 
    public float duracionPowerUp = 5f; 

    void Update()
    {
        transform.Translate(Vector3.down * velocidad * Time.deltaTime);


        if (transform.position.y < -6f) 
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            NaveController nave = collision.gameObject.GetComponent<NaveController>();

            if (nave != null)
            {
                nave.ActivateDoubleShot(duracionPowerUp);

                Destroy(gameObject);
            }
        }
    }
}