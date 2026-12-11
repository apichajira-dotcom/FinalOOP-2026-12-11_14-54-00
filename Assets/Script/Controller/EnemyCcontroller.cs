using UnityEngine;

public class EnemyAIController : MonoBehaviour
{
    [Header("Unit Prefabs")]
    [SerializeField] private GameObject[] enemyUnits;

    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnInterval = 5f;

    private float nextSpawnTime;

    private void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnUnit();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void SpawnUnit()
    {
        if (enemyUnits.Length == 0)
            return;

        int randomIndex = Random.Range(0, enemyUnits.Length);

        Instantiate(
            enemyUnits[randomIndex],
            spawnPoint.position,
            Quaternion.identity
        );
    }
}