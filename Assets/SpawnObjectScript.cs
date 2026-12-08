using UnityEngine;

public class SpawnObjectScript : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    private GameManager gm;

    void Start()
    {
        gm = GameManager.Instance; 
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gm != null)
        {
            rb.linearVelocity = Vector2.left * (speed + gm.speedMultiplier);
        }
        else
        {
            // Fallback caso o GameManager não seja encontrado
            rb.linearVelocity = Vector2.left * speed;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verificamos se colidimos com o objeto que tem a tag "Destroyer"
        if (other.CompareTag("Destroyer"))
        {
            // Em vez de 'Destroy(gameObject)', nós o desativamos.
            // Isso o "devolve" para o pool para ser reutilizado. OTIMIZACAO!!!!
            gameObject.SetActive(false);
        }
    }
    
}
