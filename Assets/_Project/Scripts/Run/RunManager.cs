using System;
using System.Collections.Generic;
using UnityEngine;

// Singleton that keeps game state between scenes: Soul currency and purchased upgrade cards.
// Created automatically before the first scene loads. Saved with PlayerPrefs (meta-progression).
public class RunManager : MonoBehaviour
{
    private const string SoulsKey = "run.souls";
    private const string CardsKey = "run.cards";
    private const string InitKey = "run.init";
    private const string UnlockedKey = "run.unlocked";

    // Placeholder economy, tune after playtests.
    public const int StartingSouls = 1000;
    public const int WinReward = 150;

    public static RunManager Instance { get; private set; }

    private readonly List<StatCard> ownedCards = new List<StatCard>();
    private List<StatCard> catalog;

    public int Souls { get; private set; }
    public IReadOnlyList<StatCard> OwnedCards => ownedCards;

    // All purchasable cards, loaded from Resources/Cards, sorted in a stable order.
    public IReadOnlyList<StatCard> Catalog => catalog;

    // Levels from Resources/Levels in name order (Level_01 ... Level_05).
    private List<LevelData> levels;
    public IReadOnlyList<LevelData> Levels => levels;

    // Index of the highest level the player may enter. Level 1 is always open.
    public int HighestUnlocked { get; private set; }
    public int SelectedLevelIndex { get; private set; }
    public LevelData CurrentLevel => levels != null && levels.Count > 0 ? levels[SelectedLevelIndex] : null;
    public bool IsLevelUnlocked(int index) => index >= 0 && index < levels.Count && index <= HighestUnlocked;
    public event Action<int> OnLevelSelected;

    public event Action<int> OnSoulsChanged;
    public event Action OnCardsChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        var go = new GameObject("RunManager");
        DontDestroyOnLoad(go);
        go.AddComponent<RunManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        catalog = new List<StatCard>(Resources.LoadAll<StatCard>("Cards"));
        catalog.Sort((a, b) => string.Compare(b.name, a.name, StringComparison.Ordinal)); // Vitality, Power, Guard (matches the Figma order)
        levels = new List<LevelData>(Resources.LoadAll<LevelData>("Levels"));
        levels.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
        Load();
        SelectedLevelIndex = Mathf.Clamp(HighestUnlocked, 0, Mathf.Max(0, levels.Count - 1));
    }

    public bool IsOwned(StatCard card) => card != null && ownedCards.Contains(card);
    public bool CanAfford(StatCard card) => card != null && Souls >= card.soulCost;

    // Buys a card with Souls. Returns false if already owned or not enough Souls.
    public bool TryPurchase(StatCard card)
    {
        if (card == null || IsOwned(card) || !CanAfford(card)) return false;
        Souls -= card.soulCost;
        ownedCards.Add(card);
        Save();
        OnSoulsChanged?.Invoke(Souls);
        OnCardsChanged?.Invoke();
        return true;
    }

    public bool SelectLevel(int index)
    {
        if (!IsLevelUnlocked(index)) return false;
        SelectedLevelIndex = index;
        OnLevelSelected?.Invoke(index);
        return true;
    }

    // Called when the selected level is won: opens the next level and selects it.
    public void CompleteCurrentLevel()
    {
        if (SelectedLevelIndex == HighestUnlocked && HighestUnlocked < levels.Count - 1)
        {
            HighestUnlocked++;
            Save();
        }
        SelectLevel(Mathf.Min(SelectedLevelIndex + 1, HighestUnlocked));
    }

    public void AddSouls(int amount)
    {
        if (amount <= 0) return;
        Souls += amount;
        Save();
        OnSoulsChanged?.Invoke(Souls);
    }

    // Wipes the saved progress (for testing).
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(InitKey);
        Load();
        SelectedLevelIndex = 0;
        OnSoulsChanged?.Invoke(Souls);
        OnCardsChanged?.Invoke();
    }

    private void Load()
    {
        ownedCards.Clear();
        if (!PlayerPrefs.HasKey(InitKey))
        {
            Souls = StartingSouls;
            HighestUnlocked = 0;
            PlayerPrefs.SetInt(InitKey, 1);
            Save();
            return;
        }
        Souls = PlayerPrefs.GetInt(SoulsKey, 0);
        HighestUnlocked = Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 0), 0, Mathf.Max(0, levels.Count - 1));
        foreach (var name in PlayerPrefs.GetString(CardsKey, "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var card = catalog.Find(c => c.name == name);
            if (card != null) ownedCards.Add(card);
        }
    }

    private void Save()
    {
        PlayerPrefs.SetInt(SoulsKey, Souls);
        PlayerPrefs.SetInt(UnlockedKey, HighestUnlocked);
        PlayerPrefs.SetString(CardsKey, string.Join(",", ownedCards.ConvertAll(c => c.name)));
        PlayerPrefs.Save();
    }
}
