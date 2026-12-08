using UnityEngine;

public class CloudMover : MonoBehaviour
{
    // Vamos definir uma velocidade aleatória para cada nuvem
    public float minSpeed = 0.5f;
    public float maxSpeed = 1.5f;
    
    private float currentSpeed;

    // Usamos OnEnable em vez de Start, para que a velocidade
    // seja redefinida toda vez que a nuvem for "reciclada" do pool.
    void OnEnable()
    {
        // Define uma velocidade aleatória para esta nuvem
        currentSpeed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Move a nuvem para a esquerda
        transform.Translate(Vector2.left * currentSpeed * Time.deltaTime);
    }

    // Exatamente como o script do inimigo,
    // ele se desativa quando toca o "Destroyer".
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Destroyer"))
        {
            gameObject.SetActive(false);
        }
    }
}