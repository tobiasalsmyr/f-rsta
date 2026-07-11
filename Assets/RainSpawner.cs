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
    public float fenceClearance = 0.35f;
    public float earlyBigDropChance = 0.08f;
    public int smallDropsBeforeGuaranteedBig = 10;
    public bool megaDropsUnlocked = false;
    public float megaDropChance = 0.1f;
    public float dangerousDropChance = 0.1f;
    public float rainbowDangerDropChance = 0.05f;
    public float rainbowDangerWarningTime = 7f;
    public int normalDropValue = 1;
    public int bigDropValue = 2;
    public int megaDropValue = 5;

    private int smallDropsSinceBigDrop = 0;
    private Transform fenceParent;
    private bool rainbowDangerActive = false;
    private readonly Rect shopSafeArea = new Rect(-6.95f, 2.15f, 2.7f, 2.7f);
    private readonly Rect sinkSafeArea = new Rect(4.25f, -2.35f, 2.7f, 2.7f);

    void Start()
    {
        InvokeRepeating(nameof(SpawnDrop), 1f, spawnEvery);
    }

    void SpawnDrop()
    {
        if (rainbowDangerActive)
            return;

        if (Random.value < rainbowDangerDropChance)
        {
            StartCoroutine(SpawnRainbowDangerDrop());
            return;
        }

        Vector2 spawnPoint = GetSafeSpawnPoint();
        float randomX = spawnPoint.x;
        float randomZ = spawnPoint.y;

        Vector3 groundPos = new Vector3(randomX, warningGroundHeight, randomZ);
        bool isDangerousDrop = Random.value < dangerousDropChance;
        bool isMegaDrop = !isDangerousDrop && ShouldSpawnMegaDrop();
        bool isBigDrop = !isDangerousDrop && !isMegaDrop && ShouldSpawnBigDrop();
        GameObject warning = CreateWarning(groundPos, isBigDrop, isMegaDrop, isDangerousDrop);

        StartCoroutine(SpawnAfterWarning(randomX, randomZ, warning, isBigDrop, isMegaDrop, isDangerousDrop));
    }

    Vector2 GetSafeSpawnPoint()
    {
        const int maxAttempts = 30;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 candidate = new Vector2(Random.Range(-areaSize, areaSize), Random.Range(-areaSize, areaSize));
            if (!IsOnFence(candidate))
            {
                return candidate;
            }
        }

        return Vector2.zero;
    }

    bool IsOnFence(Vector2 point)
    {
        if (fenceParent == null)
        {
            GameObject fence = GameObject.Find("Play Area Fence");
            fenceParent = fence != null ? fence.transform : null;
        }

        if (fenceParent == null)
        {
            return false;
        }

        Collider[] fenceColliders = fenceParent.GetComponentsInChildren<Collider>();
        foreach (Collider fenceCollider in fenceColliders)
        {
            Bounds bounds = fenceCollider.bounds;
            bool insideX = point.x >= bounds.min.x - fenceClearance && point.x <= bounds.max.x + fenceClearance;
            bool insideZ = point.y >= bounds.min.z - fenceClearance && point.y <= bounds.max.z + fenceClearance;

            if (insideX && insideZ)
            {
                return true;
            }
        }

        return false;
    }

    IEnumerator SpawnRainbowDangerDrop()
    {
        rainbowDangerActive = true;

        GameObject warning = CreateRainbowDangerWarning();
        float elapsed = 0f;

        while (elapsed < rainbowDangerWarningTime)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / rainbowDangerWarningTime);

            if (warning != null)
            {
                float warningSize = Mathf.Lerp(1.5f, areaSize * 2.7f, progress);
                warning.transform.localScale = new Vector3(warningSize, 0.03f, warningSize);
                SetRenderColor(warning, Color.Lerp(new Color(1f, 0.1f, 0.1f), Color.black, progress));
            }

            yield return null;
        }

        if (warning != null)
        {
            Destroy(warning);
        }

        GameObject blackFlood = CreateSolidFlood("Black Flood Warning", Color.black);
        yield return new WaitForSeconds(0.25f);

        if (blackFlood != null)
        {
            Destroy(blackFlood);
        }

        GameObject flood = CreateRainbowFlood();
        GameObject rainbowDrop = CreateRainbowDrop();

        yield return new WaitForSeconds(0.2f);

        BucketCollector bucket = FindObjectOfType<BucketCollector>();
        if (bucket != null && !IsInSafeArea(bucket.transform.position))
        {
            GameOverMenu.Show(FindObjectOfType<Canvas>());
        }

        yield return new WaitForSeconds(1.3f);

        if (flood != null)
        {
            Destroy(flood);
        }

        if (rainbowDrop != null)
        {
            Destroy(rainbowDrop);
        }

        rainbowDangerActive = false;
    }

    GameObject CreateRainbowDangerWarning()
    {
        GameObject warning = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        warning.name = "RainbowDangerWarning";
        warning.transform.position = new Vector3(0f, warningGroundHeight + 0.02f, 0f);
        warning.transform.localScale = new Vector3(1.5f, 0.03f, 1.5f);

        Collider collider = warning.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        SetRenderColor(warning, new Color(1f, 0.1f, 0.1f));
        return warning;
    }

    GameObject CreateRainbowFlood()
    {
        GameObject flood = new GameObject("Rainbow Flood");
        Rect worldArea = new Rect(-areaSize, -areaSize, areaSize * 2f, areaSize * 2f);

        CreateFloodBands(flood.transform, worldArea, new Rect[] { shopSafeArea, sinkSafeArea });
        return flood;
    }

    GameObject CreateSolidFlood(string name, Color color)
    {
        GameObject flood = new GameObject(name);
        Rect worldArea = new Rect(-areaSize, -areaSize, areaSize * 2f, areaSize * 2f);
        CreateFloodRects(flood.transform, worldArea, new Rect[] { shopSafeArea, sinkSafeArea }, color);
        return flood;
    }

    void CreateFloodBands(Transform parent, Rect worldArea, Rect[] safeAreas)
    {
        Color[] rainbowColors = new Color[]
        {
            Color.red,
            new Color(1f, 0.45f, 0f),
            Color.yellow,
            Color.green,
            Color.cyan,
            Color.blue,
            new Color(0.65f, 0f, 1f)
        };

        int bandCount = 14;
        float bandWidth = worldArea.width / bandCount;

        for (int i = 0; i < bandCount; i++)
        {
            float minX = worldArea.xMin + bandWidth * i;
            Rect band = new Rect(minX, worldArea.yMin, bandWidth, worldArea.height);
            Color color = rainbowColors[i % rainbowColors.Length];

            CreateFloodRects(parent, band, safeAreas, color);
        }
    }

    void CreateFloodRects(Transform parent, Rect band, Rect[] safeAreas, Color color)
    {
        foreach (Rect piece in CutSafeAreas(band, safeAreas))
        {
            if (piece.width <= 0.01f || piece.height <= 0.01f)
                continue;

            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plane.name = "RainbowFloodPiece";
            plane.transform.SetParent(parent);
            plane.transform.position = new Vector3(piece.center.x, warningGroundHeight + 0.035f, piece.center.y);
            plane.transform.localScale = new Vector3(piece.width, 0.03f, piece.height);

            Collider collider = plane.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }

            Renderer renderer = plane.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = CreateFloodMaterial(color);
            }
        }
    }

    System.Collections.Generic.List<Rect> CutSafeAreas(Rect source, Rect[] safeAreas)
    {
        System.Collections.Generic.List<Rect> pieces = new System.Collections.Generic.List<Rect> { source };

        foreach (Rect safeArea in safeAreas)
        {
            System.Collections.Generic.List<Rect> nextPieces = new System.Collections.Generic.List<Rect>();
            foreach (Rect piece in pieces)
            {
                nextPieces.AddRange(CutRect(piece, safeArea));
            }

            pieces = nextPieces;
        }

        return pieces;
    }

    System.Collections.Generic.IEnumerable<Rect> CutRect(Rect source, Rect cutout)
    {
        float overlapMinX = Mathf.Max(source.xMin, cutout.xMin);
        float overlapMaxX = Mathf.Min(source.xMax, cutout.xMax);
        float overlapMinY = Mathf.Max(source.yMin, cutout.yMin);
        float overlapMaxY = Mathf.Min(source.yMax, cutout.yMax);

        if (overlapMinX >= overlapMaxX || overlapMinY >= overlapMaxY)
        {
            yield return source;
            yield break;
        }

        if (source.xMin < overlapMinX)
            yield return Rect.MinMaxRect(source.xMin, source.yMin, overlapMinX, source.yMax);

        if (overlapMaxX < source.xMax)
            yield return Rect.MinMaxRect(overlapMaxX, source.yMin, source.xMax, source.yMax);

        if (source.yMin < overlapMinY)
            yield return Rect.MinMaxRect(overlapMinX, source.yMin, overlapMaxX, overlapMinY);

        if (overlapMaxY < source.yMax)
            yield return Rect.MinMaxRect(overlapMinX, overlapMaxY, overlapMaxX, source.yMax);
    }

    GameObject CreateRainbowDrop()
    {
        GameObject rainbowDrop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rainbowDrop.name = "Rainbow Danger Raindrop";
        rainbowDrop.transform.position = new Vector3(0f, 1.1f, 0f);
        rainbowDrop.transform.localScale = new Vector3(areaSize * 2.2f, 0.25f, areaSize * 2.2f);

        Collider collider = rainbowDrop.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        Renderer renderer = rainbowDrop.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = CreateFloodMaterial(new Color(0.9f, 0.1f, 1f, 0.85f));
        }

        return rainbowDrop;
    }

    Material CreateFloodMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = shader != null ? new Material(shader) : new Material(Shader.Find("Sprites/Default"));
        material.color = color;
        return material;
    }

    bool IsInSafeArea(Vector3 position)
    {
        Vector2 point = new Vector2(position.x, position.z);
        return shopSafeArea.Contains(point) || sinkSafeArea.Contains(point);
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
