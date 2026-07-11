using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BucketCollector : MonoBehaviour
{
    public int drops = 0;
    public TextMeshProUGUI dropText;
    public TextMeshProUGUI moneyText;
    public int maxDrops = 10;
    public KeyCode emptyKey = KeyCode.N;
    public int money = 0;
    public int dropValue = 1;
    public bool moneyMultiplierUnlocked = false;
    public float moneyMultiplierChance = 0.5f;
    public AudioClip waterSplashSound;
    public float waterSplashVolume = 0.8f;
    private bool canSellAtSink = false;
    private Canvas canvas;
    private AudioSource audioSource;

    void Start()
    {
        canvas = dropText != null ? dropText.GetComponentInParent<Canvas>() : FindObjectOfType<Canvas>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;

        if (moneyText == null)
        {
            CreateMoneyDisplay(canvas);
        }

        BucketShop.CreateShop(this, canvas);
        BucketSink.CreateSink(this, canvas);
        PlayAreaFence.CreateFence();
        BonusTimer.Create(this, canvas);
        GameStartMenu.Show(canvas);

        UpdateDropText();
        UpdateMoneyText();
    }

    void Update()
    {
        if (canSellAtSink && Input.GetKeyDown(emptyKey))
        {
            SellDrops();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        CollectDrop(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        CollectDrop(collision.gameObject);
    }

    void CollectDrop(GameObject drop)
    {
        if (!drop.activeInHierarchy || !drop.name.ToLower().Contains("raindrop"))
            return;

        if (drop.GetComponent<DangerDrop>() != null)
        {
            drop.SetActive(false);
            Destroy(drop);
            GameOverMenu.Show(canvas);
            return;
        }

        RaindropValue raindropValue = drop.GetComponent<RaindropValue>();
        int baseValue = raindropValue != null ? raindropValue.value : 1;

        drops = Mathf.Min(drops + baseValue * dropValue, maxDrops);
        UpdateDropText();
        PlayWaterSplashSound();

        drop.SetActive(false);
        Destroy(drop);
    }

    void PlayWaterSplashSound()
    {
        if (waterSplashSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(waterSplashSound, waterSplashVolume);
        }
    }

    public int SellDrops()
    {
        if (drops < 10)
            return 0;

        int earned = drops / 10;
        if (moneyMultiplierUnlocked && Random.value < moneyMultiplierChance)
        {
            earned *= 2;
        }

        money += earned;
        drops = drops % 10;
        UpdateDropText();
        UpdateMoneyText();
        return earned;
    }

    void UpdateDropText()
    {
        if (dropText != null)
        {
            dropText.text = "Droppar: " + drops + "/" + maxDrops;
        }
    }

    void UpdateMoneyText()
    {
        if (moneyText != null)
        {
            moneyText.text = "Pengar: " + money + "p";
        }
    }

    public bool SpendMoney(int amount)
    {
        if (money < amount)
            return false;

        money -= amount;
        UpdateMoneyText();
        return true;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateMoneyText();
    }

    public void SetDropValue(int newDropValue)
    {
        dropValue = newDropValue;
    }

    public void SetMaxDrops(int newMaxDrops)
    {
        maxDrops = newMaxDrops;
        drops = Mathf.Min(drops, maxDrops);
        UpdateDropText();
    }

    public void SetCanSellAtSink(bool canSell)
    {
        canSellAtSink = canSell;
    }

    public void EnableMoneyMultiplier()
    {
        moneyMultiplierUnlocked = true;
    }

    void CreateMoneyDisplay(Canvas canvas)
    {
        if (canvas == null)
            return;

        GameObject moneyBox = new GameObject("MoneyBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        moneyBox.transform.SetParent(canvas.transform, false);

        RectTransform boxRect = moneyBox.GetComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(1f, 1f);
        boxRect.anchorMax = new Vector2(1f, 1f);
        boxRect.pivot = new Vector2(1f, 1f);
        boxRect.anchoredPosition = new Vector2(-20f, -20f);
        boxRect.sizeDelta = new Vector2(170f, 54f);

        Image boxImage = moneyBox.GetComponent<Image>();
        boxImage.color = new Color(0f, 0f, 0f, 0.55f);

        GameObject moneyTextObject = new GameObject("MoneyText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        moneyTextObject.transform.SetParent(moneyBox.transform, false);

        RectTransform textRect = moneyTextObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        moneyText = moneyTextObject.GetComponent<TextMeshProUGUI>();
        moneyText.fontSize = 28f;
        moneyText.alignment = TextAlignmentOptions.Center;
        moneyText.color = Color.white;
        moneyText.raycastTarget = false;
    }
}
