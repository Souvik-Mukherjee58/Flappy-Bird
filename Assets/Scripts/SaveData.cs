using UnityEngine;

// Coins the player has collected across all runs.
public static class Wallet
{
    const string Key = "Coins";

    public static int Coins => PlayerPrefs.GetInt(Key, 0);

    public static void Add(int amount)
    {
        PlayerPrefs.SetInt(Key, Coins + amount);
    }

    public static bool TrySpend(int amount)
    {
        if (Coins < amount) return false;
        PlayerPrefs.SetInt(Key, Coins - amount);
        PlayerPrefs.Save();
        return true;
    }

    // Keys pay for continuing a run after crashing.
    const string KeysKey = "Keys";
    public const int KeyPrice = 30;  // coins per key in the shop

    public static int Keys => PlayerPrefs.GetInt(KeysKey, 0);

    public static void AddKeys(int amount)
    {
        PlayerPrefs.SetInt(KeysKey, Keys + amount);
        PlayerPrefs.Save();
    }

    public static bool TrySpendKeys(int amount)
    {
        if (Keys < amount) return false;
        PlayerPrefs.SetInt(KeysKey, Keys - amount);
        PlayerPrefs.Save();
        return true;
    }
}

// Sound settings, saved between sessions.
public static class GameSettings
{
    public static float Volume
    {
        get => PlayerPrefs.GetFloat("Volume", 1f);
        set { PlayerPrefs.SetFloat("Volume", Mathf.Clamp01(value)); Apply(); }
    }

    public static bool Muted
    {
        get => PlayerPrefs.GetInt("Muted", 0) == 1;
        set { PlayerPrefs.SetInt("Muted", value ? 1 : 0); Apply(); }
    }

    public static void Apply()
    {
        AudioListener.volume = Muted ? 0f : Volume;
    }
}

// Which shop items the player owns and has equipped, saved by name so adding items never mixes them up.
public static class Unlocks
{
    public const string Skins = "Skin", Places = "Place", Trails = "Trail";

    public static bool IsOwned(string category, string name, int price) =>
        price <= 0 || PlayerPrefs.GetInt("Owned_" + category + "_" + name, 0) == 1;

    public static void SetOwned(string category, string name)
    {
        PlayerPrefs.SetInt("Owned_" + category + "_" + name, 1);
        PlayerPrefs.Save();
    }

    public static string GetSelected(string category, string fallback) => PlayerPrefs.GetString("Selected_" + category, fallback);

    public static void SetSelected(string category, string name)
    {
        PlayerPrefs.SetString("Selected_" + category, name);
        PlayerPrefs.Save();
    }

    // The first version of the shop saved bird skins by position; carry those purchases over once.
    public static void MigrateOldSkinSaves()
    {
        if (PlayerPrefs.HasKey("SkinsMigrated")) return;
        string[] oldOrder = { "Sunny", "Coral", "Lavender", "Snow" };
        for (int i = 1; i < oldOrder.Length; i++)
            if (PlayerPrefs.GetInt("SkinOwned" + i, 0) == 1) SetOwned(Skins, oldOrder[i]);
        if (PlayerPrefs.HasKey("Skin"))
            SetSelected(Skins, oldOrder[Mathf.Clamp(PlayerPrefs.GetInt("Skin", 0), 0, oldOrder.Length - 1)]);
        PlayerPrefs.SetInt("SkinsMigrated", 1);
        PlayerPrefs.Save();
    }

    public static int SelectedIndex(string category, string[] names)
    {
        string selected = GetSelected(category, names[0]);
        int index = System.Array.IndexOf(names, selected);
        return index >= 0 ? index : 0;
    }
}

// Bird colours that can be bought with coins. Sprites live in Assets/Resources/Skins.
public static class SkinCatalog
{
    public readonly struct Skin
    {
        public readonly string Name;
        public readonly int Price;
        public readonly string Resource;  // null = the bird's original sprites

        public Skin(string name, int price, string resource)
        {
            Name = name; Price = price; Resource = resource;
        }
    }

    public static readonly Skin[] All =
    {
        new Skin("Sunny", 0, null),
        new Skin("Coral", 25, "Skins/coral"),
        new Skin("Sky", 40, "Skins/sky"),
        new Skin("Mint", 40, "Skins/mint"),
        new Skin("Lavender", 50, "Skins/lavender"),
        new Skin("Tangerine", 60, "Skins/tangerine"),
        new Skin("Bubblegum", 75, "Skins/bubblegum"),
        new Skin("Snow", 100, "Skins/snow"),
        new Skin("Ruby", 120, "Skins/ruby"),
        new Skin("Rainbow", 250, "Skins/rainbow"),
    };

    static string[] names;
    static string[] Names => names ??= System.Array.ConvertAll(All, s => s.Name);

    public static Sprite DefaultBody, DefaultWingUp, DefaultWingDown;

    public static int Selected
    {
        get => Unlocks.SelectedIndex(Unlocks.Skins, Names);
        set => Unlocks.SetSelected(Unlocks.Skins, All[value].Name);
    }

    public static bool IsOwned(int index) => Unlocks.IsOwned(Unlocks.Skins, All[index].Name, All[index].Price);

    public static void SetOwned(int index) => Unlocks.SetOwned(Unlocks.Skins, All[index].Name);

    public static Sprite Body(int index) => Load(index, "_body", DefaultBody);
    public static Sprite WingUp(int index) => Load(index, "_wingup", DefaultWingUp);
    public static Sprite WingDown(int index) => Load(index, "_wingdown", DefaultWingDown);

    static Sprite Load(int index, string suffix, Sprite fallback)
    {
        string resource = All[index].Resource;
        if (resource == null) return fallback;
        Sprite sprite = Resources.Load<Sprite>(resource + suffix);
        return sprite != null ? sprite : fallback;
    }
}
