using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GameOverMenu
{
    private static GameObject menu;

    public static void Show(Canvas canvas)
    {
        if (menu != null || canvas == null)
            return;

        Time.timeScale = 0f;

        menu = new GameObject("GameOverMenu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        menu.transform.SetParent(canvas.transform, false);

        RectTransform menuRect = menu.GetComponent<RectTransform>();
        menuRect.anchorMin = Vector2.zero;
        menuRect.anchorMax = Vector2.one;
        menuRect.offsetMin = Vector2.zero;
        menuRect.offsetMax = Vector2.zero;

        Image background = menu.GetComponent<Image>();
        background.color = new Color(0.08f, 0f, 0f, 0.9f);

        CreateText("YOU DIED", 54f, new Vector2(0f, 70f), new Vector2(600f, 80f), FontStyles.Bold);
        CreateButton();
    }

    static void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static void CreateButton()
    {
        GameObject buttonObject = new GameObject("RestartButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(menu.transform, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -35f);
        rect.sizeDelta = new Vector2(240f, 64f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.9f, 0.1f, 0.1f, 1f);

        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(Restart);

        TextMeshProUGUI text = CreateText("RESTART", 28f, Vector2.zero, new Vector2(220f, 52f), FontStyles.Bold);
        text.transform.SetParent(buttonObject.transform, false);
    }

    static TextMeshProUGUI CreateText(string text, float fontSize, Vector2 position, Vector2 size, FontStyles style)
    {
        GameObject textObject = new GameObject(text, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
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
