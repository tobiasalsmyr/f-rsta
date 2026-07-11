using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BucketShop : MonoBehaviour
{
    private BucketCollector bucket;
    private GameObject menu;
    private TextMeshProUGUI moneyText;
    private TextMeshProUGUI doubleDropsText;
    private TextMeshProUGUI capacityText;
    private TextMeshProUGUI statusText;
    private bool doubleDropsBought = false;
    private bool capacityBought = false;
    private bool bucketInShop = false;

    private const int DoubleDropsCost = 3;
    private const int CapacityCost = 5;

    public static void CreateShop(BucketCollector bucket, Canvas canvas)
    {
        if (FindObjectOfType<BucketShop>() != null || bucket == null || canvas == null)
            return;

        GameObject shopPlane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        shopPlane.name = "Bucket Shop";
        shopPlane.transform.position = new Vector3(-5.6f, 0.04f, 3.5f);
        shopPlane.transform.localScale = new Vector3(0.25f, 1f, 0.25f);

        Renderer renderer = shopPlane.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material shopMaterial = shader != null ? new Material(shader) : renderer.material;
        shopMaterial.color = new Color(0.1f, 0.75f, 0.45f);
        renderer.material = shopMaterial;

        MeshCollider meshCollider = shopPlane.GetComponent<MeshCollider>();
        if (meshCollider != null)
        {
            meshCollider.convex = false;
            meshCollider.isTrigger = false;
        }

        GameObject triggerZone = new GameObject("Bucket Shop Trigger");
        triggerZone.transform.position = shopPlane.transform.position;

        BoxCollider trigger = triggerZone.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.7f, 1.6f, 2.7f);
        trigger.center = new Vector3(0f, 0.8f, 0f);

        BucketShop shop = triggerZone.AddComponent<BucketShop>();
        shop.bucket = bucket;
        shop.CreateMenu(canvas);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<BucketCollector>() != bucket)
            return;

        bucketInShop = true;
        ShowMenu(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<BucketCollector>() != bucket)
            return;

        bucketInShop = false;
        ShowMenu(false);
    }

    void Update()
    {
        if (bucketInShop)
        {
            UpdateMenuText();
        }

        if (bucketInShop && Input.GetKeyDown(KeyCode.E))
        {
            BuyDoubleDrops();
        }

        if (bucketInShop && Input.GetKeyDown(KeyCode.R))
        {
            BuyCapacityUpgrade();
        }
    }

    void ShowMenu(bool isVisible)
    {
        if (menu == null)
            return;

        menu.SetActive(isVisible);

        if (isVisible)
        {
            UpdateMenuText();
        }
    }

    void BuyDoubleDrops()
    {
        if (doubleDropsBought)
        {
            SetStatus("Already bought.");
            return;
        }

        if (!bucket.SpendMoney(DoubleDropsCost))
        {
            SetStatus("Need " + DoubleDropsCost + "p.");
            UpdateMenuText();
            return;
        }

        doubleDropsBought = true;
        bucket.SetDropValue(2);
        SetStatus("Bought! Drops now count x2.");
        UpdateMenuText();
    }

    void BuyCapacityUpgrade()
    {
        if (capacityBought)
        {
            SetStatus("Already bought.");
            return;
        }

        if (!bucket.SpendMoney(CapacityCost))
        {
            SetStatus("Need " + CapacityCost + "p.");
            UpdateMenuText();
            return;
        }

        capacityBought = true;
        bucket.SetMaxDrops(20);
        SetStatus("Bought! Bucket holds 20.");
        UpdateMenuText();
    }

    void UpdateMenuText()
    {
        if (moneyText != null)
        {
            moneyText.text = "Money: " + bucket.money + "p";
        }

        if (doubleDropsText != null)
        {
            doubleDropsText.text = doubleDropsBought ? "Double Drops: Bought" : "Double Drops - 3p";
        }

        if (capacityText != null)
        {
            capacityText.text = capacityBought ? "20 Drop Bucket: Bought" : "20 Drop Bucket - 5p";
        }
    }

    void SetStatus(string text)
    {
        if (statusText != null)
        {
            statusText.text = text;
        }
    }

    void CreateMenu(Canvas canvas)
    {
        menu = new GameObject("ShopMenu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        menu.transform.SetParent(canvas.transform, false);

        RectTransform menuRect = menu.GetComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0.5f, 0.5f);
        menuRect.anchorMax = new Vector2(0.5f, 0.5f);
        menuRect.pivot = new Vector2(0.5f, 0.5f);
        menuRect.anchoredPosition = Vector2.zero;
        menuRect.sizeDelta = new Vector2(420f, 330f);

        Image menuImage = menu.GetComponent<Image>();
        menuImage.color = new Color(0.05f, 0.08f, 0.1f, 0.9f);

        CreateMenuText("ShopTitle", "Bucket Shop", 34f, new Vector2(0f, 130f), new Vector2(360f, 44f), FontStyles.Bold);
        moneyText = CreateMenuText("ShopMoney", "Money: 0p", 24f, new Vector2(0f, 92f), new Vector2(360f, 34f), FontStyles.Normal);
        doubleDropsText = CreateUpgradeButton("DoubleDropsButton", "Double Drops - 3p", new Vector2(0f, 42f), BuyDoubleDrops);
        capacityText = CreateUpgradeButton("CapacityButton", "20 Drop Bucket - 5p", new Vector2(0f, -16f), BuyCapacityUpgrade);
        statusText = CreateMenuText("ShopStatus", "E buys double drops. R buys capacity.", 18f, new Vector2(0f, -84f), new Vector2(360f, 46f), FontStyles.Normal);
        CreateMenuText("ShopHint", "Walk away to close", 17f, new Vector2(0f, -132f), new Vector2(360f, 30f), FontStyles.Italic);

        menu.SetActive(false);
    }

    TextMeshProUGUI CreateUpgradeButton(string objectName, string label, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(menu.transform, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300f, 48f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.1f, 0.75f, 0.45f, 1f);

        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(onClick);

        TextMeshProUGUI buttonText = CreateMenuText(objectName + "Text", label, 21f, Vector2.zero, new Vector2(280f, 38f), FontStyles.Bold);
        buttonText.transform.SetParent(buttonObject.transform, false);
        return buttonText;
    }

    TextMeshProUGUI CreateMenuText(string objectName, string text, float fontSize, Vector2 position, Vector2 size, FontStyles style)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(menu.transform, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI textMesh = textObject.GetComponent<TextMeshProUGUI>();
        textMesh.text = text;
        textMesh.fontSize = fontSize;
        textMesh.fontStyle = style;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.color = Color.white;
        textMesh.raycastTarget = false;

        return textMesh;
    }
}
