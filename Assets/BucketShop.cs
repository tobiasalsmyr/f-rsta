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
    private TextMeshProUGUI megaDropsText;
    private TextMeshProUGUI moneyBoostText;
    private TextMeshProUGUI statusText;
    private bool doubleDropsBought = false;
    private bool capacityBought = false;
    private bool megaDropsBought = false;
    private bool moneyBoostBought = false;
    private bool bucketInShop = false;

    private const int DoubleDropsCost = 3;
    private const int CapacityCost = 5;
    private const int MegaDropsCost = 7;
    private const int MoneyBoostCost = 10;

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

        if (bucketInShop && Input.GetKeyDown(KeyCode.T))
        {
            BuyMegaDropUpgrade();
        }

        if (bucketInShop && Input.GetKeyDown(KeyCode.Y))
        {
            BuyMoneyBoostUpgrade();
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

    void BuyMegaDropUpgrade()
    {
        if (megaDropsBought)
        {
            SetStatus("Already bought.");
            return;
        }

        if (!bucket.SpendMoney(MegaDropsCost))
        {
            SetStatus("Need " + MegaDropsCost + "p.");
            UpdateMenuText();
            return;
        }

        RainSpawner rainSpawner = FindObjectOfType<RainSpawner>();
        if (rainSpawner != null)
        {
            rainSpawner.EnableMegaDrops();
        }

        megaDropsBought = true;
        SetStatus("Bought! Mega drops unlocked.");
        UpdateMenuText();
    }

    void BuyMoneyBoostUpgrade()
    {
        if (moneyBoostBought)
        {
            SetStatus("Already bought.");
            return;
        }

        if (!bucket.SpendMoney(MoneyBoostCost))
        {
            SetStatus("Need " + MoneyBoostCost + "p.");
            UpdateMenuText();
            return;
        }

        moneyBoostBought = true;
        bucket.EnableMoneyMultiplier();
        SetStatus("Bought! Sales can double.");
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

        if (megaDropsText != null)
        {
            megaDropsText.text = megaDropsBought ? "MEGA DROP: Bought" : "MEGA DROP - 7p";
        }

        if (moneyBoostText != null)
        {
            moneyBoostText.text = moneyBoostBought ? "Lucky Sales: Bought" : "Lucky Sales - 10p";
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
        menuRect.sizeDelta = new Vector2(460f, 450f);

        Image menuImage = menu.GetComponent<Image>();
        menuImage.color = new Color(0.05f, 0.08f, 0.1f, 0.9f);

        CreateMenuText("ShopTitle", "Bucket Shop", 34f, new Vector2(0f, 190f), new Vector2(400f, 44f), FontStyles.Bold);
        moneyText = CreateMenuText("ShopMoney", "Money: 0p", 24f, new Vector2(0f, 152f), new Vector2(400f, 34f), FontStyles.Normal);
        doubleDropsText = CreateUpgradeButton("DoubleDropsButton", "Double Drops - 3p", new Vector2(0f, 102f), BuyDoubleDrops);
        capacityText = CreateUpgradeButton("CapacityButton", "20 Drop Bucket - 5p", new Vector2(0f, 44f), BuyCapacityUpgrade);
        megaDropsText = CreateUpgradeButton("MegaDropsButton", "MEGA DROP - 7p", new Vector2(0f, -14f), BuyMegaDropUpgrade);
        moneyBoostText = CreateUpgradeButton("MoneyBoostButton", "Lucky Sales - 10p", new Vector2(0f, -72f), BuyMoneyBoostUpgrade);
        statusText = CreateMenuText("ShopStatus", "E: double. R: capacity. T: mega. Y: lucky.", 18f, new Vector2(0f, -142f), new Vector2(400f, 46f), FontStyles.Normal);
        CreateMenuText("ShopHint", "Walk away to close", 17f, new Vector2(0f, -192f), new Vector2(400f, 30f), FontStyles.Italic);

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
