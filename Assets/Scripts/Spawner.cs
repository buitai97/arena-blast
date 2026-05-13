using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject zombiePrefab;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float spawnInterval = 5f;
    [SerializeField] int maxZombiesAlive = 5;

    float nextSpawnTime = 0f;

    void Update()
    {
        if (zombiePrefab == null || spawnPoints.Length == 0)
        {
            return;
        }

        int zombiesAlive = FindObjectsByType<Zombie>(FindObjectsSortMode.None).Length;

        if (zombiesAlive >= maxZombiesAlive)
        {
            return;
        }

        if (Time.time >= nextSpawnTime)
        {
            SpawnZombie();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnZombie()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        UnityEngine.AI.NavMeshHit hit;

        if (UnityEngine.AI.NavMesh.SamplePosition(spawnPoint.position, out hit, 10f, UnityEngine.AI.NavMesh.AllAreas))
        {
            Instantiate(zombiePrefab, hit.position, spawnPoint.rotation);
        }
        else
        {
            //Debug.LogWarning("No NavMesh found near spawn point: " + spawnPoint.name);
        }
    }
}