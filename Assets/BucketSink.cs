using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BucketSink : MonoBehaviour
{
    private BucketCollector bucket;
    private GameObject hint;
    private TextMeshProUGUI hintText;

    public static void CreateSink(BucketCollector bucket, Canvas canvas)
    {
        if (FindObjectOfType<BucketSink>() != null || bucket == null || canvas == null)
            return;

        GameObject sinkPlane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sinkPlane.name = "Sink";
        sinkPlane.transform.position = new Vector3(5.6f, 0.04f, -1.0f);
        sinkPlane.transform.localScale = new Vector3(0.25f, 1f, 0.25f);

        Renderer renderer = sinkPlane.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material sinkMaterial = shader != null ? new Material(shader) : renderer.material;
        sinkMaterial.color = new Color(0.15f, 0.45f, 0.95f);
        renderer.material = sinkMaterial;

        MeshCollider meshCollider = sinkPlane.GetComponent<MeshCollider>();
        if (meshCollider != null)
        {
            meshCollider.convex = false;
            meshCollider.isTrigger = false;
        }

        GameObject triggerZone = new GameObject("Sink Trigger");
        triggerZone.transform.position = sinkPlane.transform.position;

        BoxCollider trigger = triggerZone.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.7f, 1.6f, 2.7f);
        trigger.center = new Vector3(0f, 0.8f, 0f);

        BucketSink sink = triggerZone.AddComponent<BucketSink>();
        sink.bucket = bucket;
        sink.CreateHint(canvas);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<BucketCollector>() != bucket)
            return;

        bucket.SetCanSellAtSink(true);
        ShowHint(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<BucketCollector>() != bucket)
            return;

        bucket.SetCanSellAtSink(false);
        ShowHint(false);
    }

    void Update()
    {
        if (hint != null && hint.activeSelf)
        {
            hintText.text = bucket.drops >= 10 ? "Press N to sell water" : "Need 10 drops to sell";
        }
    }

    void CreateHint(Canvas canvas)
    {
        hint = new GameObject("SinkHint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        hint.transform.SetParent(canvas.transform, false);

        RectTransform hintRect = hint.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 0f);
        hintRect.anchorMax = new Vector2(0.5f, 0f);
        hintRect.pivot = new Vector2(0.5f, 0f);
        hintRect.anchoredPosition = new Vector2(0f, 24f);
        hintRect.sizeDelta = new Vector2(300f, 48f);

        Image hintImage = hint.GetComponent<Image>();
        hintImage.color = new Color(0f, 0f, 0f, 0.65f);

        GameObject textObject = new GameObject("SinkHintText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(hint.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        hintText = textObject.GetComponent<TextMeshProUGUI>();
        hintText.fontSize = 22f;
        hintText.alignment = TextAlignmentOptions.Center;
        hintText.color = Color.white;
        hintText.raycastTarget = false;

        ShowHint(false);
    }

    void ShowHint(bool isVisible)
    {
        if (hint != null)
        {
            hint.SetActive(isVisible);
        }
    }
}
