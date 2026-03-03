using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public partial class NaveController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 10f;
    
    [Header("Configuración de Disparo")]
    public GameObject misilPrefab;
    private bool isDoubleShotActive = false;
    public Transform firePoint;
    public GameObject explosionPrefab;
    private AudioSource audioSource; 
    public AudioClip laserNormalClip;  
    public AudioClip laserDobleClip;  
    public GameObject powerUpIcon;           // Icono del PowerUp
    public TMPro.TextMeshProUGUI powerUpTimer; // Texto del temporizador
    private Camera cam;
    
    private float mitadAncho;
    
    private Vector2 direccion = Vector2.zero;
    
    void Start()
    {
        cam = Camera.main;
        audioSource = GetComponent<AudioSource>();
        
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            mitadAncho = sr.bounds.extents.x;
        else
            mitadAncho = 0.5f;
    }
    
    void Update()
    {
        MoverNave();
        ControlarDisparo();
    }
    
    void ControlarDisparo()
{
    if (Input.GetKeyDown(KeyCode.Space))
    {
        Fire();
    }
}

    void MoverNave()
    {
         
        float movimientoH = Input.GetAxisRaw("Horizontal");
        
       if (Mathf.Abs(movimientoH) > 0.01f)
        {
            direccion = new Vector2(movimientoH, 0);
        }
        else if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D) || 
                Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow))
        {
            direccion = Vector2.zero;
        }
        
       
        transform.Translate(Vector3.right * direccion.x * velocidad * Time.deltaTime);
        
        Vector3 posNave = transform.position;
        Vector3 viewportPos = cam.WorldToViewportPoint(posNave);
        
        Vector3 minWorld = cam.ViewportToWorldPoint(new Vector3(0, viewportPos.y, viewportPos.z - cam.transform.position.z));
        Vector3 maxWorld = cam.ViewportToWorldPoint(new Vector3(1, viewportPos.y, viewportPos.z - cam.transform.position.z));
        
        float xClamp = Mathf.Clamp(posNave.x, minWorld.x + mitadAncho, maxWorld.x - mitadAncho);
        transform.position = new Vector3(xClamp, posNave.y, posNave.z);
    }
    
    public void SetMovimiento(float x, float y)
    {
        direccion = new Vector2(x, y);
    }
    
    public void PararMovimiento()
    {
        direccion = Vector2.zero;
    }
    
    public void Fire()
    {
        if (isDoubleShotActive)
            {
                Instantiate(misilPrefab, transform.position + new Vector3(-0.3f, 0, 0), Quaternion.identity);
                Instantiate(misilPrefab, transform.position + new Vector3(0.3f, 0, 0), Quaternion.identity);
                audioSource.clip = laserDobleClip;
            }
            else
            {
                Instantiate(misilPrefab, transform.position, Quaternion.identity);
                audioSource.clip = laserNormalClip;
            }
        if (audioSource != null)
        {
            audioSource.Play();
        }
        Debug.Log("DIsparo");
    }
    void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.gameObject.CompareTag("enemy"))
    {
        Destroy(collision.gameObject);
        
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        
        Destroy(gameObject);
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOverScene");
    }
    
}
IEnumerator DoubleShotRoutine(float duration)
{
    isDoubleShotActive = true;
    
    powerUpIcon.SetActive(true);
    powerUpTimer.gameObject.SetActive(true);
    
    while (duration > 0)
    {
        powerUpTimer.text = "Double Shot: " + Mathf.Ceil(duration).ToString();
        
        yield return new WaitForSeconds(1f);
        
        duration -= 1f;
    }
    
    powerUpIcon.SetActive(false);
    powerUpTimer.gameObject.SetActive(false);
    
    isDoubleShotActive = false;
}
public void ActivateDoubleShot(float duration)
{
    StartCoroutine(DoubleShotRoutine(duration));
}
}