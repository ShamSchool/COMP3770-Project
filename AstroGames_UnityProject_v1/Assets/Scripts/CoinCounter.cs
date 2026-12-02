using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Creates the level's coins and displays the number collected this run.</summary>
public class CoinCounter : MonoBehaviour
{
    [SerializeField] private Vector2[] coinPositions;
    private TMP_Text counterText;
    private int collected;
    private Sprite coinSprite;
    private Texture2D coinTexture;

    private void Start()
    {
        CreateCounter();
        CreateCoinSprite();
        foreach (Vector2 position in coinPositions)
        {
            GameObject coin = new GameObject("Coin");
            coin.transform.SetParent(transform, false);
            coin.transform.position = position;
            SpriteRenderer renderer = coin.AddComponent<SpriteRenderer>();
            renderer.sprite = coinSprite;
            renderer.sortingOrder = 8;
            CircleCollider2D trigger = coin.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.4f;
            coin.AddComponent<CoinPickup>().Initialize(this);
        }
        UpdateCounter();
    }

    public void CollectCoin()
    {
        collected++;
        UpdateCounter();
    }

    private void CreateCounter()
    {
        GameObject canvasObject = new GameObject("Coin Counter UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        GameObject panel = new GameObject("Coin Counter Background", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = Vector2.one;
        panelRect.pivot = Vector2.one;
        panelRect.anchoredPosition = new Vector2(-24, -22);
        panelRect.sizeDelta = new Vector2(280, 62);
        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.035f, 0.07f, 0.13f, 0.85f);
        background.raycastTarget = false;
        GameObject label = new GameObject("Coin Counter", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(panelRect, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(18, 0);
        rect.offsetMax = new Vector2(-18, 0);
        counterText = label.GetComponent<TMP_Text>();
        counterText.fontSize = 32;
        counterText.alignment = TextAlignmentOptions.Left;
        counterText.fontStyle = FontStyles.Bold;
        counterText.color = new Color(1f, 0.84f, 0.25f);
        counterText.raycastTarget = false;
    }

    private void UpdateCounter()
    {
        if (counterText != null) counterText.text = "Coins: " + collected + " / " + coinPositions.Length;
    }

    private void CreateCoinSprite()
    {
        const int size = 32;
        coinTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        coinTexture.filterMode = FilterMode.Point;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - 15.5f) / 12f;
                float dy = (y - 15.5f) / 15f;
                float radius = dx * dx + dy * dy;
                Color color = radius > 1f ? Color.clear : radius > 0.72f ? new Color(0.65f, 0.35f, 0.03f) : new Color(1f, 0.78f, 0.12f);
                if (radius < 0.65f && x >= 11 && x <= 14) color = new Color(1f, 0.95f, 0.55f);
                coinTexture.SetPixel(x, y, color);
            }
        }
        coinTexture.Apply();
        coinSprite = Sprite.Create(coinTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 40f);
    }

    private void OnDestroy()
    {
        if (coinSprite != null) Destroy(coinSprite);
        if (coinTexture != null) Destroy(coinTexture);
    }
}
