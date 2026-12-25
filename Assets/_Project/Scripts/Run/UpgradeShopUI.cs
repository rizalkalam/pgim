using System;
using UnityEngine;
using UnityEngine.UI;

// LobbyPrepare screen: three upgrade slots, each buys one StatCard with Souls through RunManager.
public class UpgradeShopUI : MonoBehaviour
{
    [Serializable]
    public class Slot
    {
        public Text nameText;
        public Text statsText;
        public Text descText;
        public Text priceText;
        public Image iconImage;
        public Button buyButton;
        public Text buyLabel;
    }

    [SerializeField] private Slot[] slots = new Slot[3];
    [SerializeField] private Text messageText;

    void OnEnable()
    {
        var run = RunManager.Instance;
        if (run == null) return;
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i;
            if (slots[i].buyButton != null)
            {
                slots[i].buyButton.onClick.RemoveAllListeners();
                slots[i].buyButton.onClick.AddListener(() => Buy(index));
            }
        }
        run.OnSoulsChanged += HandleChanged;
        run.OnCardsChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (RunManager.Instance == null) return;
        RunManager.Instance.OnSoulsChanged -= HandleChanged;
        RunManager.Instance.OnCardsChanged -= Refresh;
    }

    private void HandleChanged(int _) => Refresh();

    private void Buy(int index)
    {
        var run = RunManager.Instance;
        if (index >= run.Catalog.Count) return;
        var card = run.Catalog[index];
        bool ok = run.TryPurchase(card);
        SetMessage(ok ? $"{card.cardName} acquired." : run.IsOwned(card) ? "Already owned." : "Not enough Souls.");
    }

    private void Refresh()
    {
        var run = RunManager.Instance;
        for (int i = 0; i < slots.Length; i++)
        {
            var s = slots[i];
            bool has = i < run.Catalog.Count;
            if (s.buyButton != null) s.buyButton.transform.parent.gameObject.SetActive(has);
            if (!has) continue;

            var card = run.Catalog[i];
            bool owned = run.IsOwned(card);
            s.nameText.text = card.cardName;
            s.statsText.text = StatsLine(card);
            s.descText.text = card.description;
            s.priceText.text = owned ? "OWNED" : card.soulCost.ToString();
            if (s.iconImage != null && card.icon != null) s.iconImage.sprite = card.icon;
            s.buyLabel.text = owned ? "Owned" : "Chose";
            s.buyButton.interactable = !owned && run.CanAfford(card);
        }
    }

    private static string StatsLine(StatCard c)
    {
        var parts = new System.Collections.Generic.List<string>();
        if (c.bonusMaxHP != 0) parts.Add($"+{c.bonusMaxHP} Max HP");
        if (c.bonusDamage != 0) parts.Add($"+{c.bonusDamage} Damage");
        if (c.bonusDefense != 0) parts.Add($"+{c.bonusDefense} Defense");
        return string.Join("  ", parts);
    }

    private void SetMessage(string text)
    {
        if (messageText != null) messageText.text = text;
    }
}
