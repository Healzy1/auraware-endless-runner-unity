using UnityEngine;
using System.Collections.Generic;

public class CloudSpawner : MonoBehaviour
{
    [Header("Cloud Prefabs")]
    [Tooltip("Arraste todos os seus prefabs de nuvem aqui")]
    public GameObject[] cloudPrefabs;

    [Header("Spawn Settings")]
    [Tooltip("A zona vertical onde as nuvens podem nascer. Ajuste o 'Size Y' do BoxCollider2D")]
    public BoxCollider2D spawnZone;
    
    [Tooltip("Tempo mínimo em segundos entre spawns de nuvens")]
    public float minSpawnTime = 3f;
    [Tooltip("Tempo máximo em segundos entre spawns de nuvens")]
    public float maxSpawnTime = 8f;

    [Header("Parallax Depth (Z-Axis)")]
    [Tooltip("Profundidade Z mínima (mais perto da câmera)")]
    public float minDepthZ = 10f;
    [Tooltip("Profundidade Z máxima (mais longe da câmera)")]
    public float maxDepthZ = 20f;
    
    [Header("Object Pool")]
    public int poolSize = 10;
    private List<GameObject> cloudPool;

    // Timer
    private float spawnTimer;
    private float currentSpawnDelay;

    void Start()
    {
        if (cloudPrefabs.Length == 0)
        {
            Debug.LogError("CloudSpawner: Nenhum prefab de nuvem foi adicionado!");
            this.enabled = false;
            return;
        }

        InitializePool();
        SetNextSpawnTime();
    }

    void InitializePool()
    {
        cloudPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            // Pega um prefab de nuvem ALEATÓRIO da sua lista
            GameObject prefabToSpawn = cloudPrefabs[Random.Range(0, cloudPrefabs.Length)];
            
            GameObject obj = Instantiate(prefabToSpawn);
            obj.SetActive(false);
            cloudPool.Add(obj);
        }
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer > currentSpawnDelay)
        {
            spawnTimer = 0;
            
            SpawnCloud();
            SetNextSpawnTime();
        }
    }

    void SpawnCloud()
    {
        // 1. Encontra uma nuvem inativa no pool
        GameObject cloud = GetInactiveCloud();
        if (cloud == null) return; // (ou expande o pool, como no GameManager)

        // 2. Define uma posição ALEATÓRIA
        Bounds bounds = spawnZone.bounds;
        
        // Pega um Y aleatório dentro da altura do 'spawnZone'
        float spawnY = Random.Range(bounds.min.y, bounds.max.y);
        
        // Pega um Z aleatório para o parallax
        float spawnZ = Random.Range(minDepthZ, maxDepthZ);

        // Usa o X do spawner, mas o Y e Z aleatórios
        Vector3 spawnPos = new Vector3(transform.position.x, spawnY, spawnZ);

        // 3. Ativa a nuvem
        cloud.transform.position = spawnPos;
        cloud.SetActive(true);
    }
    
    GameObject GetInactiveCloud()
    {
        foreach (GameObject obj in cloudPool)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }

        // Opcional: expandir o pool se não achar nenhuma
        GameObject prefabToSpawn = cloudPrefabs[Random.Range(0, cloudPrefabs.Length)];
        GameObject newObj = Instantiate(prefabToSpawn);
        newObj.SetActive(false);
        cloudPool.Add(newObj);
        return newObj;
    }

    // Define o próximo tempo de espera
    void SetNextSpawnTime()
    {
        currentSpawnDelay = Random.Range(minSpawnTime, maxSpawnTime);
    }
}