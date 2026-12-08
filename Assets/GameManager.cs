using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // Singleton para acesso rápido à distância
    public static GameManager Instance { get; private set; }

    [Header("Spawning Objects")]
    public GameObject[] spawnPrefabs;
    public GameObject[] spawnPoints;
    private List<GameObject>[] pools;
    public int poolSize = 10;

    [Header("Game State")]
    public float speedMultiplier;
    public TextMeshProUGUI distanceUI;
    private float distance;
    // Expose distance as a read-only property so other scripts can read final value
    public float Distance => distance;

    [Header("Spawn Timing")]
    private float spawnTimer;
    private float currentSpawnDelay;

    [Tooltip("O multiplicador de velocidade que consideramos como 'dificuldade máxima'")]
    public float maxDifficultyMultiplier = 15f; // Ex: o jogo para de ficar mais difícil no multiplicador 15

    [Tooltip("Tempo de espera inicial (quando speedMultiplier = 0 ou 2)")]
    public float initialMinSpawnTime = 1.8f;
    [Tooltip("Tempo de espera inicial (quando speedMultiplier = 0 ou 2)")]
    public float initialMaxSpawnTime = 3.5f;

    [Tooltip("Tempo de espera final (na dificuldade máxima)")]
    public float finalMinSpawnTime = 0.8f;
    [Tooltip("Tempo de espera final (na dificuldade máxima)")]
    public float finalMaxSpawnTime = 1.5f;
    
    private void Awake()
    {
        // Inicializa singleton
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
    }

    void Start()
    {
        // Garante que tenha o mesmo número de prefabs e de spawn points
        if (spawnPrefabs.Length != spawnPoints.Length)
        {
            Debug.LogError("GameManager Error: O número de 'Spawn Prefabs' não é igual ao número de 'Spawn Points'. Verifique o Inspector.");
            // Desativa o script para evitar erros
            this.enabled = false;
        }

        InitializePools();
        
        SetNextSpawnTime();
    }

    // Update is called once per frame
    void Update()
    {

        distanceUI.text = "Aura: " + distance.ToString("F2");
        speedMultiplier += Time.deltaTime * 0.1f;
        distance += Time.deltaTime * 0.8f;

        spawnTimer += Time.deltaTime;

        if (spawnTimer > currentSpawnDelay)
        {
            spawnTimer = 0;
            int randNum = Random.Range(0, spawnPoints.Length);

            SpawnFromPool(randNum, spawnPoints[randNum].transform.position);

            // <-- MUDANÇA: Calcula o PRÓXIMO tempo de espera aleatório
            SetNextSpawnTime();
        }

    }
    
    void SetNextSpawnTime()
    {
        // 1. Calcula o progresso da dificuldade (um valor de 0.0 a 1.0)
        // Agora podemos dividir 'speedMultiplier' direto por 'maxDifficultyMultiplier'
        float difficultyProgress = Mathf.Clamp01(speedMultiplier / maxDifficultyMultiplier);
        
        // 2. Interpola (Mathf.Lerp) o tempo de espera baseado no progresso
        float currentMinTime = Mathf.Lerp(initialMinSpawnTime, finalMinSpawnTime, difficultyProgress);
        float currentMaxTime = Mathf.Lerp(initialMaxSpawnTime, finalMaxSpawnTime, difficultyProgress);

        // 3. Define o próximo delay como um valor aleatório entre o min e max atuais
        currentSpawnDelay = Random.Range(currentMinTime, currentMaxTime);
    }
    
    void SpawnFromPool(int prefabIndex, Vector3 position)
    {
        // Pega a lista de pool correta (ex: pool do "anjin" ou pool do "pinaculo")
        List<GameObject> pool = pools[prefabIndex];

        // 1. Tenta achar um objeto INATIVO no pool
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy)
            {
                // Encontramos um!
                GameObject obj = pool[i];
                obj.transform.position = position;
                obj.transform.rotation = Quaternion.identity;
                obj.SetActive(true); // Ativa!
                return; // Sai da função
            }
        }

        // 2. Se sairmos do loop, significa que NÃO achamos um objeto inativo
        // (ex: todos os 10 estão na tela).
        // Nesse caso, criamos um novo e o adicionamos ao pool (expansão dinâmica).
        GameObject newObj = Instantiate(spawnPrefabs[prefabIndex], position, Quaternion.identity);
        pool.Add(newObj); // Adiciona o novo objeto ao pool para uso futuro
    }

    void InitializePools()
    {
        // Cria o nosso "array de listas"
        pools = new List<GameObject>[spawnPrefabs.Length];

        // Passa por cada tipo de prefab
        for (int i = 0; i < spawnPrefabs.Length; i++)
        {
            // Cria uma nova lista para esse prefab
            pools[i] = new List<GameObject>();

            // Enche essa lista com objetos inativos
            for (int j = 0; j < poolSize; j++)
            {
                GameObject obj = Instantiate(spawnPrefabs[i]);
                obj.SetActive(false); // Começa desativado
                pools[i].Add(obj);
            }
        }
    }

}
