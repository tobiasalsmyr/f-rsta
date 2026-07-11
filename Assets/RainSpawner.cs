using UnityEngine;
using System.Collections;

public class RainSpawner : MonoBehaviour
{
    public GameObject raindropPrefab;
    public GameObject warningPrefab;

    public float spawnEvery = 0.5f;
    public float areaSize = 8f;
    public float spawnHeight = 10f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnDrop), 1f, spawnEvery);
    }

    void SpawnDrop()
    {
        float randomX = Random.Range(-areaSize, areaSize);
        float randomZ = Random.Range(-areaSize, areaSize);

        Vector3 groundPos = new Vector3(randomX, 0.05f, randomZ);

        GameObject warning = Instantiate(warningPrefab, groundPos, Quaternion.identity);

        Destroy(warning, 1f);

        StartCoroutine(SpawnAfterWarning(randomX, randomZ));
    }

    IEnumerator SpawnAfterWarning(float x, float z)
    {
        yield return new WaitForSeconds(1f);

        Vector3 spawnPosition = new Vector3(x, spawnHeight, z);

        GameObject raindrop = Instantiate(raindropPrefab, spawnPosition, Quaternion.identity);

        Rigidbody raindropRigidbody = raindrop.GetComponent<Rigidbody>();
        if (raindropRigidbody != null)
        {
            raindropRigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        if (raindrop.GetComponent<RaindropCleanup>() == null)
        {
            raindrop.AddComponent<RaindropCleanup>();
        }
    }
}
