using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public int totalSpawnEnemies;
    public int numberOfRandomSpawnPoint;
    public float delayStart;
    public float spawnInterval;
    public int numberOfPowerUp;
}

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerUpPrefab;

    public Transform[] spawnPoints;

    public Wave[] waves;

    void Start()
    {
        StartCoroutine(StartWaves());
    }

    IEnumerator StartWaves()
    {
        foreach (Wave wave in waves)
        {
            yield return new WaitForSeconds(wave.delayStart);

            // Spawn PowerUp
            for (int i = 0; i < wave.numberOfPowerUp; i++)
            {
                int randomIndex = Random.Range(0, spawnPoints.Length);
                Instantiate(powerUpPrefab,
                    spawnPoints[randomIndex].position,
                    Quaternion.identity);
            }

            // เลือก spawn points แบบสุ่ม
            List<Transform> selectedPoints = new List<Transform>();

            List<Transform> temp = new List<Transform>(spawnPoints);

            for (int i = 0; i < wave.numberOfRandomSpawnPoint; i++)
            {
                int index = Random.Range(0, temp.Count);
                selectedPoints.Add(temp[index]);
                temp.RemoveAt(index);
            }

            // Spawn Enemy
            for (int i = 0; i < wave.totalSpawnEnemies; i++)
            {
                Transform spawnPoint =
                    selectedPoints[Random.Range(0, selectedPoints.Count)];

                Instantiate(enemyPrefab,
                    spawnPoint.position,
                    Quaternion.identity);

                yield return new WaitForSeconds(wave.spawnInterval);
            }

            // รอจนกว่า enemy หมด
            while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
            {
                yield return null;
            }
        }
    }
}
