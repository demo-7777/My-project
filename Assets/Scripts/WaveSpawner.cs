using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemiesPerWave = 5;
    public float timeBetweenSpawns = 0.8f;
    public float timeBetweenWaves = 4f;
    public Transform[] spawnPoints; // set in the Inspector


    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves() {
        int wave = 1;
        while (true) {
            Debug.Log("Wave " + wave + " starting!");

            for (int i=0;i<enemiesPerWave;i++) {
                // pick a random spawn point from the array.
                Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
                Instantiate(enemyPrefab, point.position, point.rotation);
                yield return new WaitForSeconds(timeBetweenSpawns);
            }

            wave++;
            enemiesPerWave += 2; // make each wave slightly bigger
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }
}
