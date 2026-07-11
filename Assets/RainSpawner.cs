using UnityEngine;
using System.Collections;

public class RainSpawner : MonoBehaviour
{
    public GameObject raindropPrefab;
    public GameObject warningPrefab;

    public float spawnEvery = 0.5f;
    public float areaSize = 8f;
    public float spawnHeight = 10f;
    public float warningTime = 1.25f;
    public float warningGroundHeight = 0.08f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnDrop), 1f, spawnEvery);
    }

    void SpawnDrop()
    {
        float randomX = Random.Range(-areaSize, areaSize);
        float randomZ = Random.Range(-areaSize, areaSize);

        Vector3 groundPos = new Vector3(randomX, warningGroundHeight, randomZ);
        GameObject warning = CreateWarning(groundPos);

        StartCoroutine(SpawnAfterWarning(randomX, randomZ, warning));
    }

    IEnumerator SpawnAfterWarning(float x, float z, GameObject warning)
    {
        yield return new WaitForSeconds(warningTime);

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

        if (warning != null)
        {
            Destroy(warning);
        }
    }

    GameObject CreateWarning(Vector3 position)
    {
        GameObject warning = warningPrefab != null
            ? Instantiate(warningPrefab, position, Quaternion.identity)
            : GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        warning.name = "WarningCircle";
        warning.transform.position = position;

        if (warningPrefab == null)
        {
            warning.transform.localScale = new Vector3(0.8f, 0.02f, 0.8f);

            Renderer renderer = warning.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.red;
            }
        }

        Collider[] colliders = warning.GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }

        Renderer[] renderers = warning.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = true;
        }

        return warning;
    }
}
