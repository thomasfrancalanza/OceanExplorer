using UnityEngine;

[CreateAssetMenu(fileName = "PointGiverData", menuName = "Game Data/Point Giver Data")]
public class PointGiverData : ScriptableObject
{
    public GameObject pointGiverPrefab;

    public float minSpawnTime;
    public float maxSpawnTime;
}
