using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BonusTimer : MonoBehaviour
{
    public float roundSeconds = 30f;
    public int weight0 = 20;
    public int weight1 = 30;
    public int weight2 = 10;
    public int weight3 = 10;
    public float fourPointChance = 0.5f;

    private BucketCollector bucket;
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI rewardText;
    private float timer = 0f;
    private bool isRolling = false;

    public static void Create(BucketCollector bucket, Canvas canvas)
    {
        if (FindObjectOfType<BonusTimer>() != null || bucket == null || canvas == null)
            return;

        GameObject timerObject = new GameObject("BonusTimer");
        BonusTimer bonusTimer = timerObject.AddComponent<BonusTimer>();
        bonusTimer.bucket = bucket;
        bonusTimer.CreateDisplay(canvas);
    }

    void Update()
    {
        if (Time.timeScale == 0f || isRolling)
            return;

        timer += Time.deltaTime;
        UpdateTimerText();

        if (timer >= roundSeconds)
        {
            timer = 0f;
            StartCoroutine(RollReward());
        }
    }

    IEnumerator RollReward()
    {
        isRolling = true;
        int reward = PickReward();

        for (int i = 0; i < 18; i++)
        {
            rewardText.text = Random.Range(0, 5) + "p";
            yield return new WaitForSeconds(0.08f);
        }

        rewardText.text = reward + "p";

        if (reward > 0)
        {
            bucket.AddMoney(reward);
        }

        yield return new WaitForSeconds(1.2f);
        rewardText.text = "";
        isRolling = false;
    }

    int PickReward()
    {
        if (Random.value < fourPointChance)
            return 4;

        int totalWeight = weight0 + weight1 + weight2 + weight3;
        if (totalWeight <= 0)
            return 0;

        int roll = Random.Range(0, totalWeight);

        if (roll < weight0)
            return 0;

        roll -= weight0;
        if (roll < weight1)
            return 1;

        roll -= weight1;
        if (roll < weight2)
            return 2;

        roll -= weight2;
        return 3;
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = "Bonus: " + Mathf.FloorToInt(timer) + "/" + Mathf.FloorToInt(roundSeconds);
        }
    }

    void CreateDisplay(Canvas canvas)
    {
        GameObject panel = new GameObject("BonusTimerPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -54f);
        panelRect.sizeDelta = new Vector2(260f, 58f);

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.55f);

        timerText = CreateText("BonusTimerText", panel.transform, new Vector2(0f, 12f), new Vector2(240f, 26f), 20f);
        rewardText = CreateText("BonusRewardText", panel.transform, new Vector2(0f, -15f), new Vector2(240f, 26f), 24f);
        rewardText.fontStyle = FontStyles.Bold;
        rewardText.color = new Color(1f, 0.9f, 0.15f);

        UpdateTimerText();
        rewardText.text = "";
    }

    TextMeshProUGUI CreateText(string name, Transform parent, Vector2 position, Vector2 size, float fontSize)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }
}
