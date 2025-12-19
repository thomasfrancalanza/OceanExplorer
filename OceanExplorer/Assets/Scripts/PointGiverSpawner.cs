using UnityEngine;
using System.Collections;

public class PointGiverSpawner : MonoBehaviour
{
    public PointGiverData data;

    public int spawnedCount = 0;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < 10; i++)
        {
            float waitTime = Random.Range(data.minSpawnTime, data.maxSpawnTime);

            yield return new WaitForSeconds(waitTime);

            Instantiate(data.pointGiverPrefab, transform.position, Quaternion.identity);
            spawnedCount++;
        }
    }
}
