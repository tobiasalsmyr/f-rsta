using UnityEngine;

public class RainSpawner : MonoBehaviour
{
    public GameObject raindropPrefab;
    public float spawnEvery = 0.6f;
    public float areaSize = 4f;
    public float spawnHeight = 10f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnDrop), 1f, spawnEvery);
    }

    void SpawnDrop()
    {
        float randomX = Random.Range(-areaSize, areaSize);
        float randomZ = Random.Range(-areaSize, areaSize);

        Vector3 spawnPosition = new Vector3(randomX, spawnHeight, randomZ);

        Instantiate(raindropPrefab, spawnPosition, Quaternion.identity);
    }
}