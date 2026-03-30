using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class wave
{
    public int totalSpawnEnemies;
    public int numberOfRandomSpawnPoint;
    public float delayStart;
    public float spawnInterval;
    public int numberOfPowerUp;
}

public class SpawnManager : MonoBehaviour
{
    [Header("Spawn Setup")]
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;
    public GameObject powerUpPrefab;

    [Header("Wave Setup")]
    public Wave[] waves;

    private int currentEnemyCount = 0;

    void Start()
    {
        StartCoroutine(SpawnWaveRoutine());
    }

    IEnumerator SpawnWaveRoutine()
    {
        for (int w = 0; w < waves.Length; w++)
        {
            Wave wave = waves[w];

            Debug.Log("Start Wave " + (w + 1));

           
            yield return new WaitForSeconds(wave.delayStart);

           
            List<int> randomIndexes = GetRandomSpawnPoints(wave.numberOfRandomSpawnPoint);

            int spawnCount = 0;

            
            while (spawnCount < wave.totalSpawnEnemies)
            {
                foreach (int index in randomIndexes)
                {
                    SpawnEnemy(index);
                    spawnCount++;

                    if (spawnCount >= wave.totalSpawnEnemies)
                        break;

                    yield return new WaitForSeconds(wave.spawnInterval);
                }
            }

            
            for (int i = 0; i < wave.numberOfPowerUp; i++)
            {
                int randIndex = Random.Range(0, spawnPoints.Length);
                Instantiate(powerUpPrefab, spawnPoints[randIndex].position, Quaternion.identity);
            }

            
            yield return new WaitUntil(() => currentEnemyCount == 0);

            Debug.Log("End Wave " + (w + 1));
        }

        Debug.Log("All Waves Completed");
    }

    void SpawnEnemy(int index)
    {
        Transform point = spawnPoints[index];
        GameObject enemy = Instantiate(enemyPrefab, point.position, Quaternion.identity);

        currentEnemyCount++;

        Enemy enemyScript = enemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.onDeath += OnEnemyDeath;
        }
    }

    void OnEnemyDeath()
    {
        currentEnemyCount--;
    }

    List<int> GetRandomSpawnPoints(int count)
    {
        List<int> result = new List<int>();

        while (result.Count < count)
        {
            int rand = Random.Range(0, spawnPoints.Length);

            if (!result.Contains(rand))
            {
                result.Add(rand);
            }
        }

        return result;
    }
}