using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Builds and drives all UI added on top of the scene: HUD, pause screen, Game Over extras and the main menu.
// New labels and buttons are copies of the scene's "Game Over" text and "Play Again" button, so they share their style.
public class GameUI : MonoBehaviour
{
    static readonly Color DarkGreen = SpriteFactory.Hex(0x1F4A35);

    LogicScript logic;
    Canvas canvas;
    Text labelTemplate;
    Button buttonTemplate;
    readonly List<Text> tintedTexts = new List<Text>();

    // HUD
    Text startPrompt, coinText, keyText, powerUpText, pauseTitle, pauseHint;
    Image coinIcon, keyIcon;
    Button pauseButton;
    Text pauseButtonText;

    // Game Over
    Text bestText, medalText;
    Image medalImage;

    // "Continue?" prompt
    GameObject revivePanel;
    Text reviveCostText, reviveCountdownText;

    // Menu
    GameObject menuRoot, mainPanel, shopPanel, settingsPanel;
    Text menuStatsText, shopCoinsText, muteButtonText;

    public Canvas Canvas => canvas;

    public void Build(LogicScript owner)
    {
        logic = owner;
        if (logic.scoreText == null || logic.gameOverScreen == null) return;

        canvas = logic.scoreText.canvas;
        labelTemplate = logic.gameOverScreen.GetComponentInChildren<Text>(true);
        buttonTemplate = logic.gameOverScreen.GetComponentInChildren<Button>(true);
        SpriteFactory.Font = logic.scoreText.font;
        GameSettings.Apply();

        Transform root = canvas.transform;

        // Score: pin to the top-left corner so it stays on screen in any aspect ratio (same spot as before in landscape).
        Text score = logic.scoreText;
        Anchor(score.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(127f, -76f));
        score.raycastTarget = false;
        tintedTexts.Add(score);
        if (labelTemplate != null) tintedTexts.Add(labelTemplate);

        if (labelTemplate == null || buttonTemplate == null) return;

        startPrompt = Label(root, Application.isMobilePlatform ? "Tap to start" : "Press Space or click to start",
            70, new Vector2(0f, -300f), new Vector2(1600f, 120f));

        coinIcon = MakeImage(root, SpriteFactory.Coin(), new Vector2(80f, 80f));
        Anchor(coinIcon.rectTransform, Vector2.one, new Vector2(0f, 1f), new Vector2(-330f, -55f));
        coinText = Label(root, "0", 80, Vector2.zero, new Vector2(260f, 100f), TextAnchor.MiddleLeft);
        Anchor(coinText.rectTransform, Vector2.one, new Vector2(0f, 1f), new Vector2(-235f, -45f));

        keyIcon = MakeImage(root, SpriteFactory.Key(), new Vector2(90f, 45f));
        Anchor(keyIcon.rectTransform, Vector2.one, new Vector2(0f, 1f), new Vector2(-335f, -162f));
        keyText = Label(root, "0", 80, Vector2.zero, new Vector2(260f, 100f), TextAnchor.MiddleLeft);
        Anchor(keyText.rectTransform, Vector2.one, new Vector2(0f, 1f), new Vector2(-235f, -135f));

        pauseButton = MakeButton(root, "Pause", Vector2.zero, new Vector2(240f, 90f), () => logic.TogglePause(), 50);
        Anchor((RectTransform)pauseButton.transform, Vector2.one, Vector2.one, new Vector2(-50f, -255f));
        pauseButtonText = pauseButton.GetComponentInChildren<Text>(true);

        powerUpText = Label(root, "", 60, Vector2.zero, new Vector2(1200f, 100f));
        Anchor(powerUpText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f));

        pauseTitle = Label(root, "Paused", 150, new Vector2(0f, 120f), new Vector2(1400f, 200f));
        pauseHint = Label(root, Application.isMobilePlatform ? "Tap Resume to continue" : "Press Esc or P, or click Resume",
            60, new Vector2(0f, -20f), new Vector2(1600f, 100f));

        // Game Over extras.
        Transform over = logic.gameOverScreen.transform;
        bestText = Label(over, "", 70, new Vector2(0f, 190f), new Vector2(1600f, 110f));
        medalImage = MakeImage(over, null, new Vector2(120f, 120f));
        medalImage.rectTransform.anchoredPosition = new Vector2(-330f, 330f);
        medalText = Label(over, "", 70, new Vector2(100f, 330f), new Vector2(700f, 120f), TextAnchor.MiddleLeft);
        MakeButton(over, "Menu", new Vector2(0f, -330f), new Vector2(569.51f, 113.1f), () => logic.goToMenu(), 68);

        BuildRevivePrompt(root);
        BuildMenu(root);
        UpdateCoins();
        HideAll();
    }

    void BuildRevivePrompt(Transform root)
    {
        revivePanel = Rect(root, "Continue Prompt");
        var backdrop = revivePanel.AddComponent<Image>();
        backdrop.color = new Color(0f, 0f, 0f, 0.35f);

        Label(revivePanel.transform, "Continue?", 140, new Vector2(0f, 260f), new Vector2(1400f, 200f), TextAnchor.MiddleCenter, false)
            .color = Color.white;
        reviveCostText = Label(revivePanel.transform, "", 64, new Vector2(0f, 140f), new Vector2(1600f, 100f), TextAnchor.MiddleCenter, false);
        reviveCostText.color = Color.white;
        reviveCountdownText = Label(revivePanel.transform, "", 120, new Vector2(0f, 20f), new Vector2(400f, 160f), TextAnchor.MiddleCenter, false);
        reviveCountdownText.color = SpriteFactory.Hex(0xFFD23F);

        MakeButton(revivePanel.transform, "Continue", new Vector2(0f, -120f), new Vector2(569.51f, 113.1f), () => logic.UseRevive(), 68);
        MakeButton(revivePanel.transform, "No thanks", new Vector2(0f, -260f), new Vector2(569.51f, 113.1f), () => logic.DeclineRevive(), 60);
    }

    // ---------- state changes ----------

    void HideAll()
    {
        SetActive(menuRoot, false);
        SetActive(revivePanel, false);
        SetActive(startPrompt, false);
        SetActive(pauseButton, false);
        SetActive(pauseTitle, false);
        SetActive(pauseHint, false);
        SetPowerUpText("");
        if (logic.gameOverScreen != null) logic.gameOverScreen.SetActive(false);
    }

    void SetHud(bool visible)
    {
        if (logic.scoreText != null) logic.scoreText.gameObject.SetActive(visible);
        SetActive(coinIcon, visible);
        SetActive(coinText, visible);
        SetActive(keyIcon, visible);
        SetActive(keyText, visible);
    }

    public void ShowMenu()
    {
        HideAll();
        SetHud(false);
        SetActive(menuRoot, true);
        ShowPanel(mainPanel);
    }

    public void ShowReady(bool continuing)
    {
        HideAll();
        SetHud(true);
        if (startPrompt != null)
        {
            if (continuing) startPrompt.text = Application.isMobilePlatform ? "Tap to continue" : "Press Space or click to continue";
            else startPrompt.text = Application.isMobilePlatform ? "Tap to start" : "Press Space or click to start";
        }
        SetActive(startPrompt, true);
    }

    public void ShowRevivePrompt(int cost, int keys)
    {
        HideAll();
        SetHud(true);
        if (reviveCostText != null)
            reviveCostText.text = "Use " + cost + (cost == 1 ? " key" : " keys") + " to keep your score   (you have " + keys + ")";
        SetActive(revivePanel, true);
    }

    public void SetReviveCountdown(int seconds)
    {
        string s = seconds.ToString();
        if (reviveCountdownText != null && reviveCountdownText.text != s) reviveCountdownText.text = s;
    }

    public void ShowPlaying()
    {
        HideAll();
        SetHud(true);
        SetActive(pauseButton, true);
        if (pauseButtonText != null) pauseButtonText.text = "Pause";
    }

    public void ShowPaused(bool paused)
    {
        SetActive(pauseTitle, paused);
        SetActive(pauseHint, paused);
        if (pauseButtonText != null) pauseButtonText.text = paused ? "Resume" : "Pause";
    }

    public void ShowGameOver(int score, int best, bool newBest, int coinsThisRun, int medal)
    {
        HideAll();
        SetHud(true);

        if (bestText != null)
        {
            string bestPart = newBest ? "New best: " + best + "!" : "Best: " + best;
            bestText.text = coinsThisRun > 0 ? bestPart + "     +" + coinsThisRun + " coins" : bestPart;
        }

        if (medalText != null && medalImage != null)
        {
            if (medal > 0)
            {
                string[] names = { "", "Bronze", "Silver", "Gold", "Platinum" };
                medalImage.sprite = SpriteFactory.Medal(medal);
                medalImage.gameObject.SetActive(true);
                medalText.text = names[medal] + " medal!";
                medalText.alignment = TextAnchor.MiddleLeft;
                medalText.rectTransform.anchoredPosition = new Vector2(100f, 330f);
            }
            else
            {
                medalImage.gameObject.SetActive(false);
                medalText.text = "Score " + logic.bronzeScore + " for a medal";
                medalText.alignment = TextAnchor.MiddleCenter;
                medalText.rectTransform.anchoredPosition = new Vector2(0f, 330f);
            }
        }

        if (logic.gameOverScreen != null) logic.gameOverScreen.SetActive(true);
    }

    public void UpdateCoins()
    {
        if (coinText != null) coinText.text = Wallet.Coins.ToString();
        if (keyText != null) keyText.text = Wallet.Keys.ToString();
    }

    public void SetPowerUpText(string text)
    {
        if (powerUpText != null && powerUpText.text != text) powerUpText.text = text;
    }

    public void SetTextTint(Color color)
    {
        foreach (var t in tintedTexts)
            if (t != null) t.color = color;
    }

    // ---------- menu ----------

    void BuildMenu(Transform root)
    {
        menuRoot = Rect(root, "Menu");
        var backdrop = menuRoot.AddComponent<Image>();
        backdrop.color = new Color(1f, 1f, 1f, 0.6f);  // also stops clicks reaching the game

        mainPanel = Rect(menuRoot.transform, "Main");
        Label(mainPanel.transform, "Feather Flight", 150, new Vector2(0f, 330f), new Vector2(1600f, 200f), TextAnchor.MiddleCenter, false).fontStyle = FontStyle.Bold;
        menuStatsText = Label(mainPanel.transform, "", 60, new Vector2(0f, 200f), new Vector2(1600f, 100f), TextAnchor.MiddleCenter, false);
        MakeButton(mainPanel.transform, "Play", new Vector2(0f, 60f), new Vector2(569.51f, 113.1f), () => logic.EnterReady(), 68);
        MakeButton(mainPanel.transform, "Shop", new Vector2(0f, -80f), new Vector2(569.51f, 113.1f), () => ShowPanel(shopPanel), 68);
        MakeButton(mainPanel.transform, "Settings", new Vector2(0f, -220f), new Vector2(569.51f, 113.1f), () => ShowPanel(settingsPanel), 68);

        shopPanel = Rect(menuRoot.transform, "Shop");
        BuildShop(shopPanel.transform);

        settingsPanel = Rect(menuRoot.transform, "Settings");
        BuildSettings(settingsPanel.transform);
    }

    // ---------- shop ----------

    enum ShopTab { Birds, Places, Trails, Keys }
    const int RowsPerPage = 4;

    class ShopItem
    {
        public string Name;
        public int Price;
        public bool Consumable;               // keys: bought again and again
        public Sprite Icon;
        public Color IconColour = Color.white;
        public ThemeCatalog.Theme Place;      // set for places: previewed as a little scene
        public Func<bool> Owned = () => false;
        public Func<bool> Equipped = () => false;
        public Action MarkOwned = () => { };
        public Action Equip = () => { };
        public Action Give = () => { };
    }

    class ShopRow
    {
        public GameObject Root;
        public Image Sky, Far, Near, Ground, Icon;
        public Text Name, ButtonText;
        public Button Button;
    }

    ShopTab shopTab;
    int shopPage;
    readonly Dictionary<ShopTab, List<ShopItem>> shopItems = new Dictionary<ShopTab, List<ShopItem>>();
    readonly List<ShopRow> shopRowUi = new List<ShopRow>();
    readonly Dictionary<ShopTab, Button> tabButtons = new Dictionary<ShopTab, Button>();
    Text pageText;
    Button prevPageButton, nextPageButton;

    void BuildShop(Transform panel)
    {
        Label(panel, "Shop", 130, new Vector2(0f, 420f), new Vector2(1200f, 180f), TextAnchor.MiddleCenter, false).fontStyle = FontStyle.Bold;
        shopCoinsText = Label(panel, "", 60, new Vector2(0f, 330f), new Vector2(1400f, 100f), TextAnchor.MiddleCenter, false);

        ShopTab[] tabs = { ShopTab.Birds, ShopTab.Places, ShopTab.Trails, ShopTab.Keys };
        for (int i = 0; i < tabs.Length; i++)
        {
            ShopTab tab = tabs[i];
            tabButtons[tab] = MakeButton(panel, tab.ToString(), new Vector2(-480f + i * 320f, 230f), new Vector2(300f, 90f), () =>
            {
                shopTab = tab;
                shopPage = 0;
                RefreshShop();
            }, 54);
        }

        for (int r = 0; r < RowsPerPage; r++)
        {
            var row = new ShopRow();
            row.Root = new GameObject("Shop Row", typeof(RectTransform));
            row.Root.transform.SetParent(panel, false);
            ((RectTransform)row.Root.transform).anchoredPosition = new Vector2(0f, 115f - r * 115f);

            Vector2 previewPos = new Vector2(-450f, 0f), previewSize = new Vector2(180f, 100f);
            row.Sky = MakeImage(row.Root.transform, null, previewSize);
            row.Far = MakeImage(row.Root.transform, null, previewSize);
            row.Near = MakeImage(row.Root.transform, null, previewSize);
            row.Ground = MakeImage(row.Root.transform, null, new Vector2(180f, 14f));
            row.Icon = MakeImage(row.Root.transform, null, new Vector2(110f, 100f));
            row.Icon.preserveAspect = true;
            foreach (var img in new[] { row.Sky, row.Far, row.Near, row.Icon }) img.rectTransform.anchoredPosition = previewPos;
            row.Ground.rectTransform.anchoredPosition = previewPos + new Vector2(0f, -43f);

            row.Name = Label(row.Root.transform, "", 64, new Vector2(-120f, 0f), new Vector2(450f, 110f), TextAnchor.MiddleLeft, false);
            int rowIndex = r;
            row.Button = MakeButton(row.Root.transform, "", new Vector2(330f, 0f), new Vector2(380f, 100f), () => OnShopRow(rowIndex), 54);
            row.ButtonText = row.Button.GetComponentInChildren<Text>(true);
            shopRowUi.Add(row);
        }

        prevPageButton = MakeButton(panel, "<", new Vector2(-330f, -345f), new Vector2(150f, 90f), () => { shopPage--; RefreshShop(); }, 60);
        pageText = Label(panel, "", 54, new Vector2(0f, -345f), new Vector2(400f, 90f), TextAnchor.MiddleCenter, false);
        nextPageButton = MakeButton(panel, ">", new Vector2(330f, -345f), new Vector2(150f, 90f), () => { shopPage++; RefreshShop(); }, 60);
        MakeButton(panel, "Back", new Vector2(0f, -455f), new Vector2(400f, 90f), () => ShowPanel(mainPanel), 60);

        BuildShopItems();
    }

    void BuildShopItems()
    {
        var birds = new List<ShopItem>();
        for (int i = 0; i < SkinCatalog.All.Length; i++)
        {
            int index = i;
            birds.Add(new ShopItem
            {
                Name = SkinCatalog.All[i].Name, Price = SkinCatalog.All[i].Price, Icon = SkinCatalog.Body(i),
                Owned = () => SkinCatalog.IsOwned(index),
                Equipped = () => SkinCatalog.Selected == index,
                MarkOwned = () => SkinCatalog.SetOwned(index),
                Equip = () =>
                {
                    SkinCatalog.Selected = index;
                    var bird = FindObjectOfType<BirdScript>();
                    if (bird != null) bird.ApplySkin();
                },
            });
        }
        shopItems[ShopTab.Birds] = birds;

        var places = new List<ShopItem>();
        for (int i = 0; i < ThemeCatalog.All.Length; i++)
        {
            int index = i;
            places.Add(new ShopItem
            {
                Name = ThemeCatalog.All[i].Name, Price = ThemeCatalog.All[i].Price, Place = ThemeCatalog.All[i],
                Owned = () => ThemeCatalog.IsOwned(index),
                Equipped = () => ThemeCatalog.Selected == index,
                MarkOwned = () => ThemeCatalog.SetOwned(index),
                Equip = () =>
                {
                    ThemeCatalog.Selected = index;
                    if (ThemeScript.Instance != null) ThemeScript.Instance.ApplyTheme();
                },
            });
        }
        shopItems[ShopTab.Places] = places;

        var trails = new List<ShopItem>();
        for (int i = 0; i < TrailCatalog.All.Length; i++)
        {
            int index = i;
            TrailCatalog.Style style = TrailCatalog.All[i].Style;
            trails.Add(new ShopItem
            {
                Name = TrailCatalog.All[i].Name, Price = TrailCatalog.All[i].Price,
                Icon = TrailCatalog.Icon(style), IconColour = TrailCatalog.IconColor(style),
                Owned = () => TrailCatalog.IsOwned(index),
                Equipped = () => TrailCatalog.Selected == index,
                MarkOwned = () => TrailCatalog.SetOwned(index),
                Equip = () =>
                {
                    TrailCatalog.Selected = index;
                    var trail = FindObjectOfType<TrailScript>();
                    if (trail != null) trail.SetStyle(style);
                },
            });
        }
        shopItems[ShopTab.Trails] = trails;

        shopItems[ShopTab.Keys] = new List<ShopItem>
        {
            new ShopItem { Name = "1 Key", Price = Wallet.KeyPrice, Consumable = true, Icon = SpriteFactory.Key(), Give = () => Wallet.AddKeys(1) },
            new ShopItem { Name = "5 Keys", Price = Wallet.KeyPrice * 5 - 20, Consumable = true, Icon = SpriteFactory.Key(), Give = () => Wallet.AddKeys(5) },
        };
    }

    readonly Dictionary<string, (Sprite far, Sprite near)> placePreviews = new Dictionary<string, (Sprite, Sprite)>();

    (Sprite far, Sprite near) PlacePreview(ThemeCatalog.Theme theme)
    {
        if (placePreviews.TryGetValue(theme.Name, out var cached) && cached.far != null) return cached;
        Sprite Make(bool near)
        {
            if ((near ? theme.Near : theme.Far) == ThemeCatalog.Layer.None) return null;
            Texture2D tex = ThemeCatalog.DrawLayer(theme, near, 128, 64);
            return Sprite.Create(tex, new Rect(0, 0, 128, 64), new Vector2(0.5f, 0.5f), 100f);
        }
        var result = (Make(false), Make(true));
        placePreviews[theme.Name] = result;
        return result;
    }

    void OnShopRow(int rowIndex)
    {
        List<ShopItem> items = shopItems[shopTab];
        int index = shopPage * RowsPerPage + rowIndex;
        if (index >= items.Count) return;
        ShopItem item = items[index];

        if (item.Consumable)
        {
            if (!Wallet.TrySpend(item.Price)) return;
            item.Give();
            SoundScript.Play(SoundScript.Sfx.Coin);
        }
        else
        {
            if (!item.Owned())
            {
                if (!Wallet.TrySpend(item.Price)) return;
                item.MarkOwned();
                SoundScript.Play(SoundScript.Sfx.Coin);
            }
            item.Equip();
        }
        RefreshShop();
        RefreshMenuStats();
    }

    void BuildSettings(Transform panel)
    {
        Label(panel, "Settings", 130, new Vector2(0f, 330f), new Vector2(1200f, 180f), TextAnchor.MiddleCenter, false).fontStyle = FontStyle.Bold;
        Label(panel, "Volume", 64, new Vector2(0f, 170f), new Vector2(800f, 100f), TextAnchor.MiddleCenter, false);

        Slider slider = MakeSlider(panel, new Vector2(0f, 80f), new Vector2(700f, 50f));
        slider.value = GameSettings.Volume;
        slider.onValueChanged.AddListener(v => GameSettings.Volume = v);

        Button mute = MakeButton(panel, "", new Vector2(0f, -60f), new Vector2(500f, 110f), () =>
        {
            GameSettings.Muted = !GameSettings.Muted;
            RefreshSettings();
        }, 60);
        muteButtonText = mute.GetComponentInChildren<Text>(true);

        MakeButton(panel, "Reset best score", new Vector2(0f, -200f), new Vector2(600f, 110f), () =>
        {
            PlayerPrefs.DeleteKey("HighScore");
            PlayerPrefs.Save();
            RefreshMenuStats();
        }, 54);

        MakeButton(panel, "Back", new Vector2(0f, -360f), new Vector2(400f, 100f), () => ShowPanel(mainPanel), 60);
        RefreshSettings();
    }

    void ShowPanel(GameObject panel)
    {
        SetActive(mainPanel, panel == mainPanel);
        SetActive(shopPanel, panel == shopPanel);
        SetActive(settingsPanel, panel == settingsPanel);
        RefreshMenuStats();
        RefreshShop();
        RefreshSettings();
    }

    void RefreshMenuStats()
    {
        if (menuStatsText != null)
            menuStatsText.text = "Best: " + PlayerPrefs.GetInt("HighScore", 0) + "      Coins: " + Wallet.Coins + "      Keys: " + Wallet.Keys;
        UpdateCoins();
    }

    void RefreshShop()
    {
        if (shopCoinsText != null) shopCoinsText.text = "Coins: " + Wallet.Coins + "      Keys: " + Wallet.Keys;
        if (!shopItems.TryGetValue(shopTab, out List<ShopItem> items)) return;

        foreach (var pair in tabButtons) pair.Value.interactable = pair.Key != shopTab;  // the open tab looks pressed

        int pages = Mathf.Max(1, Mathf.CeilToInt(items.Count / (float)RowsPerPage));
        shopPage = Mathf.Clamp(shopPage, 0, pages - 1);
        if (pageText != null) pageText.text = (shopPage + 1) + " / " + pages;
        if (prevPageButton != null) prevPageButton.interactable = shopPage > 0;
        if (nextPageButton != null) nextPageButton.interactable = shopPage < pages - 1;

        for (int r = 0; r < shopRowUi.Count; r++)
        {
            ShopRow row = shopRowUi[r];
            int index = shopPage * RowsPerPage + r;
            row.Root.SetActive(index < items.Count);
            if (index >= items.Count) continue;
            ShopItem item = items[index];

            row.Name.text = item.Name;

            bool place = item.Place != null;
            row.Sky.enabled = place;
            row.Ground.enabled = place;
            row.Icon.enabled = !place && item.Icon != null;
            row.Far.enabled = row.Near.enabled = false;
            if (place)
            {
                var preview = PlacePreview(item.Place);
                row.Sky.color = item.Place.Day;
                row.Ground.color = item.Place.Top;
                row.Far.sprite = preview.far;
                row.Near.sprite = preview.near;
                row.Far.enabled = preview.far != null;
                row.Near.enabled = preview.near != null;
            }
            else
            {
                row.Icon.sprite = item.Icon;
                row.Icon.color = item.IconColour;
            }

            if (item.Consumable) { row.ButtonText.text = "Buy: " + item.Price; row.Button.interactable = Wallet.Coins >= item.Price; }
            else if (item.Equipped()) { row.ButtonText.text = "Equipped"; row.Button.interactable = false; }
            else if (item.Owned()) { row.ButtonText.text = "Equip"; row.Button.interactable = true; }
            else { row.ButtonText.text = "Buy: " + item.Price; row.Button.interactable = Wallet.Coins >= item.Price; }
        }
    }

    void RefreshSettings()
    {
        if (muteButtonText != null) muteButtonText.text = GameSettings.Muted ? "Sound: Off" : "Sound: On";
    }

    // ---------- helpers ----------

    Text Label(Transform parent, string text, int size, Vector2 position, Vector2 boxSize,
        TextAnchor align = TextAnchor.MiddleCenter, bool tinted = true)
    {
        Text t = Instantiate(labelTemplate, parent);
        t.name = "Label";
        t.text = text;
        t.fontSize = size;
        t.fontStyle = FontStyle.Normal;
        t.alignment = align;
        t.color = DarkGreen;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        RectTransform rt = t.rectTransform;
        Anchor(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position);
        rt.sizeDelta = boxSize;
        rt.localScale = Vector3.one;
        t.gameObject.SetActive(true);
        if (tinted) tintedTexts.Add(t);
        return t;
    }

    Button MakeButton(Transform parent, string text, Vector2 position, Vector2 size, Action onClick, int fontSize)
    {
        Button b = Instantiate(buttonTemplate, parent);
        b.name = text + " Button";
        b.onClick = new Button.ButtonClickedEvent();  // drop the template's Restart call
        b.onClick.AddListener(() =>
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            onClick();
        });
        var rt = (RectTransform)b.transform;
        Anchor(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position);
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
        Text t = b.GetComponentInChildren<Text>(true);
        if (t != null) { t.text = text; t.fontSize = fontSize; }
        b.gameObject.SetActive(true);
        return b;
    }

    static Image MakeImage(Transform parent, Sprite sprite, Vector2 size)
    {
        var go = new GameObject("Image", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        img.rectTransform.sizeDelta = size;
        return img;
    }

    static Slider MakeSlider(Transform parent, Vector2 position, Vector2 size)
    {
        GameObject go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        foreach (var img in go.GetComponentsInChildren<Image>(true))
        {
            if (img.name == "Background") img.color = new Color(1f, 1f, 1f, 0.85f);
            else if (img.name == "Fill") img.color = SpriteFactory.Hex(0x7BC950);
            else if (img.name == "Handle") { img.color = DarkGreen; img.rectTransform.sizeDelta = new Vector2(40f, 30f); }
        }
        return go.GetComponent<Slider>();
    }

    static GameObject Rect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    static void Anchor(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
    }

    static void SetActive(Component c, bool active)
    {
        if (c != null) c.gameObject.SetActive(active);
    }

    static void SetActive(GameObject go, bool active)
    {
        if (go != null) go.SetActive(active);
    }
}
