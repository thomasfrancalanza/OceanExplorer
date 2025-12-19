using System.Collections.Generic;
using UnityEngine;

public class EnemyPathing : MonoBehaviour
{
    List<Transform> waypointsList;

    WaveConfig waveConfig;

    int waypointIndex = 0;

    void Start()
    {
        waypointsList = waveConfig.GetPathPrefab();
        transform.position = waypointsList[waypointIndex].transform.position;
    }
    void Update()
    {
        EnemyMove();
    }
    public void SetWaveConfig(WaveConfig waveConfigToSet)
    {
        waveConfig = waveConfigToSet;
    }

    void EnemyMove()
    {
        if (waypointIndex < waypointsList.Count)
        {
            var targetPosition = waypointsList[waypointIndex].transform.position;
            targetPosition.z = 0f;
            var movementThisFrame = waveConfig.GetEnemyMoveSpeed() * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position,
                targetPosition, movementThisFrame);
            if (transform.position == targetPosition)
            {
                waypointIndex++;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
