using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f;
    public int maxEnemy = 5;

    private float timer;
    private int currentEnemy;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval && currentEnemy < maxEnemy)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        currentEnemy++;
    }

    public void EnemyDestroyed()
    {
        currentEnemy--;
    }
}