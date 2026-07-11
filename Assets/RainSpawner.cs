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
    public float earlyBigDropChance = 0.08f;
    public int smallDropsBeforeGuaranteedBig = 10;
    public bool megaDropsUnlocked = false;
    public float megaDropChance = 0.1f;
    public float dangerousDropChance = 0.1f;
    public int normalDropValue = 1;
    public int bigDropValue = 2;
    public int megaDropValue = 5;

    private int smallDropsSinceBigDrop = 0;

    void Start()
    {
        InvokeRepeating(nameof(SpawnDrop), 1f, spawnEvery);
    }

    void SpawnDrop()
    {
        float randomX = Random.Range(-areaSize, areaSize);
        float randomZ = Random.Range(-areaSize, areaSize);

        Vector3 groundPos = new Vector3(randomX, warningGroundHeight, randomZ);
        bool isDangerousDrop = Random.value < dangerousDropChance;
        bool isMegaDrop = !isDangerousDrop && ShouldSpawnMegaDrop();
        bool isBigDrop = !isDangerousDrop && !isMegaDrop && ShouldSpawnBigDrop();
        GameObject warning = CreateWarning(groundPos, isBigDrop, isMegaDrop, isDangerousDrop);

        StartCoroutine(SpawnAfterWarning(randomX, randomZ, warning, isBigDrop, isMegaDrop, isDangerousDrop));
    }

    public void EnableMegaDrops()
    {
        megaDropsUnlocked = true;
    }

    bool ShouldSpawnMegaDrop()
    {
        if (!megaDropsUnlocked || Random.value >= megaDropChance)
            return false;

        smallDropsSinceBigDrop = 0;
        return true;
    }

    bool ShouldSpawnBigDrop()
    {
        if (smallDropsSinceBigDrop >= smallDropsBeforeGuaranteedBig)
        {
            smallDropsSinceBigDrop = 0;
            return true;
        }

        if (Random.value < earlyBigDropChance)
        {
            smallDropsSinceBigDrop = 0;
            return true;
        }

        smallDropsSinceBigDrop++;
        return false;
    }

    IEnumerator SpawnAfterWarning(float x, float z, GameObject warning, bool isBigDrop, bool isMegaDrop, bool isDangerousDrop)
    {
        yield return new WaitForSeconds(warningTime);

        Vector3 spawnPosition = new Vector3(x, spawnHeight, z);

        GameObject raindrop = Instantiate(raindropPrefab, spawnPosition, Quaternion.identity);
        raindrop.name = isDangerousDrop ? "Danger Raindrop" : isMegaDrop ? "Mega Raindrop" : isBigDrop ? "Big Raindrop" : "raindrop";

        if (isDangerousDrop)
        {
            raindrop.AddComponent<DangerDrop>();
            SetRenderColor(raindrop, Color.red);
        }
        else if (isMegaDrop)
        {
            raindrop.transform.localScale *= 1.9f;
        }
        else if (isBigDrop)
        {
            raindrop.transform.localScale *= 1.45f;
        }

        RaindropValue raindropValue = raindrop.GetComponent<RaindropValue>();
        if (raindropValue == null)
        {
            raindropValue = raindrop.AddComponent<RaindropValue>();
        }

        raindropValue.value = isDangerousDrop ? 0 : isMegaDrop ? megaDropValue : isBigDrop ? bigDropValue : normalDropValue;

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

    GameObject CreateWarning(Vector3 position, bool isBigDrop, bool isMegaDrop, bool isDangerousDrop)
    {
        GameObject warning = warningPrefab != null
            ? Instantiate(warningPrefab, position, Quaternion.identity)
            : GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        warning.name = "WarningCircle";
        warning.transform.position = position;

        if (isDangerousDrop)
        {
            warning.name = "DangerDropWarning";
            warning.transform.localScale *= 1.45f;
        }
        else if (isMegaDrop)
        {
            warning.name = "MegaDropWarning";
            warning.transform.localScale *= 1.7f;
        }
        else if (isBigDrop)
        {
            warning.name = "BigDropWarning";
            warning.transform.localScale *= 1.35f;
        }

        if (warningPrefab == null)
        {
            warning.transform.localScale = isDangerousDrop ? new Vector3(1.2f, 0.02f, 1.2f) : isMegaDrop ? new Vector3(1.35f, 0.02f, 1.35f) : isBigDrop ? new Vector3(1.1f, 0.02f, 1.1f) : new Vector3(0.8f, 0.02f, 0.8f);

            Renderer renderer = warning.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = GetWarningColor(isBigDrop, isMegaDrop, isDangerousDrop);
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

            renderer.material.color = GetWarningColor(isBigDrop, isMegaDrop, isDangerousDrop);
        }

        return warning;
    }

    Color GetWarningColor(bool isBigDrop, bool isMegaDrop, bool isDangerousDrop)
    {
        if (isDangerousDrop)
            return Color.black;

        if (isMegaDrop)
            return new Color(1f, 0.35f, 1f);

        if (isBigDrop)
            return Color.yellow;

        return Color.red;
    }

    void SetRenderColor(GameObject target, Color color)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.material.color = color;
        }
    }
}
