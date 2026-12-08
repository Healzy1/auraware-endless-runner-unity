using System;
using UnityEngine;

public class Parallax : MonoBehaviour
{

    Material mat;
    float distance;

    [Range(0f, 0.5f)]
    public float speed = 0.2f;
    [Tooltip("Quanto a speedMultiplier do GameManager afeta o parallax")]
    public float sensitivity = 0.5f;
    [Tooltip("Velocidade mínima do parallax")]
    public float minSpeed = 0.01f;
    [Tooltip("Velocidade máxima do parallax")]
    public float maxSpeed = 1.0f;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        // Calcula velocidade efetiva combinando a base 'speed' com o speedMultiplier do GameManager
        float effectiveSpeed = speed;
        if (GameManager.Instance != null)
        {
            effectiveSpeed = speed + GameManager.Instance.speedMultiplier * sensitivity;
        }

        // Garante limites para evitar aceleração abrupta
        effectiveSpeed = Mathf.Clamp(effectiveSpeed, minSpeed, maxSpeed);

        distance += Time.deltaTime * effectiveSpeed;
        mat.SetTextureOffset("_MainTex", Vector2.right * distance);
    }
}
