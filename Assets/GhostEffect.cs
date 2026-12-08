using UnityEngine;
using System.Collections.Generic;

public class GhostEffect : MonoBehaviour
{
    [Tooltip("O Prefab do fantasma que você criou")]
    public GameObject ghostPrefab;

    [Tooltip("O SpriteRenderer do seu jogador (geralmente um objeto filho)")]
    [SerializeField]
    private SpriteRenderer playerSprite;

    [Header("Spawning Logic")]
    [Tooltip("O tempo (em segundos) entre cada fantasma criado")]
    public float ghostDelay = 0.2f; // Recomendo começar com 0.2 ou 0.3
    private float ghostTimer;

    [Tooltip("A velocidade que o seu mundo se move para a esquerda (ex: 5). TEM QUE SER POSITIVO.")]
    public float worldScrollSpeed = 5f; 

    [Header("Object Pooling")]
    [Tooltip("Quantos fantasmas criar inicialmente na pool")]
    public int initialPoolSize = 10;
    private List<GameObject> _ghostPool;

    [HideInInspector]
    public bool makeGhosts = false;

    void Start()
    {
        _ghostPool = new List<GameObject>();
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateAndPoolGhost();
        }
    }

    private GameObject CreateAndPoolGhost()
    {
        GameObject ghost = Instantiate(ghostPrefab);
        ghost.SetActive(false);
        _ghostPool.Add(ghost);
        return ghost;
    }

    void Update()
    {
        if (makeGhosts)
        {
            ghostTimer += Time.deltaTime;

            if (ghostTimer >= ghostDelay)
            {
                SpawnGhostFromPool();
                ghostTimer = 0f;
            }
        }
        else
        {
            ghostTimer = 0f;
        }
    }

    private void SpawnGhostFromPool()
    {
        if (playerSprite == null)
        {
            Debug.LogWarning("[GhostEffect] Tentou spawnar, mas 'Player Sprite' é NULO no Inspector!");
            return;
        }

        GameObject ghost = null;
        foreach (GameObject g in _ghostPool)
        {
            if (!g.activeInHierarchy)
            {
                ghost = g;
                break;
            }
        }

        if (ghost == null)
        {
            ghost = CreateAndPoolGhost();
        }

        ghost.transform.position = transform.position;
        ghost.transform.rotation = transform.rotation;
        ghost.SetActive(true);

        GhostFade ghostFadeScript = ghost.GetComponent<GhostFade>();
        if (ghostFadeScript != null)
        {
            ghostFadeScript.SetupGhost(playerSprite, worldScrollSpeed);
        }
        else
        {
            Debug.LogWarning("Ghost Effect: O Ghost Prefab não tem o script GhostFade.cs!");
        }
    }
}