using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Presentation only: reads BattleManager / UnitController events, never drives battle logic.
public class BattleUI : MonoBehaviour
{
    [SerializeField] private BattleManager battle;

    [Header("Action buttons")]
    [SerializeField] private Button attackButton;
    [SerializeField] private Button defendButton;
    [SerializeField] private Button specialButton;
    [SerializeField] private Button endTurnButton;
    [SerializeField] private Text attackHint;
    [SerializeField] private Text defendHint;
    [SerializeField] private Text specialHint;

    [Header("Action points")]
    [SerializeField] private Text apText;
    [SerializeField] private Image[] apGems;
    [SerializeField] private Color apOnColor = new Color32(0xE8, 0x86, 0x2E, 0xFF);
    [SerializeField] private Color apOffColor = new Color32(0x3A, 0x3A, 0x4A, 0xFF);

    [Header("Result button (Retry / Continue)")]
    [SerializeField] private Button resultButton;
    [SerializeField] private Text resultButtonLabel;
    [SerializeField] private string victorySceneName = "LobbyMission";

    [Header("HP bars")]
    [SerializeField] private Image playerHpFill;
    [SerializeField] private Text playerHpText;
    [SerializeField] private Image enemyHpFill;
    [SerializeField] private Text enemyHpText;

    [Header("Labels")]
    [SerializeField] private Text turnLabel;
    [SerializeField] private Text logText;
    [SerializeField] private Text sectorText;
    [SerializeField] private Text levelNameText;
    [SerializeField] private Text turnNumberText;
    [SerializeField] private int maxLogLines = 4;

    private readonly Queue<string> logLines = new Queue<string>();

    void Start()
    {
        attackButton.onClick.AddListener(() => battle.PlayerUseSkill(battle.AttackSkill));
        defendButton.onClick.AddListener(() => battle.PlayerUseSkill(battle.DefendSkill));
        specialButton.onClick.AddListener(() => battle.PlayerUseSkill(battle.SpecialSkill));
        endTurnButton.onClick.AddListener(battle.PlayerEndTurn);
        resultButton.onClick.AddListener(OnResultClicked);
        resultButton.gameObject.SetActive(false);

        battle.OnStateChanged += HandleStateChanged;
        battle.OnPlayerInputChanged += HandleInputChanged;
        battle.OnAPChanged += HandleAPChanged;
        battle.OnTurnChanged += HandleTurnChanged;
        battle.OnLog += AddLog;
        battle.Player.OnHPChanged += (cur, max) => UpdateBar(playerHpFill, playerHpText, cur, max);
        battle.Enemy.OnHPChanged += (cur, max) => UpdateBar(enemyHpFill, enemyHpText, cur, max);

        SetupSkillTexts();
        UpdateBar(playerHpFill, playerHpText, battle.Player.currentHP, battle.Player.maxHP);
        UpdateBar(enemyHpFill, enemyHpText, battle.Enemy.currentHP, battle.Enemy.maxHP);
        HandleAPChanged(battle.CurrentAP, battle.MaxAP);
        HandleTurnChanged(Mathf.Max(1, battle.TurnNumber));
        RefreshButtons();
        logText.text = string.Empty;

        if (battle.Level != null)
        {
            if (sectorText != null) sectorText.text = battle.Level.sectorLabel;
            if (levelNameText != null) levelNameText.text = battle.Level.levelName;
        }
    }

    void OnDestroy()
    {
        if (battle == null) return;
        battle.OnStateChanged -= HandleStateChanged;
        battle.OnPlayerInputChanged -= HandleInputChanged;
        battle.OnAPChanged -= HandleAPChanged;
        battle.OnTurnChanged -= HandleTurnChanged;
        battle.OnLog -= AddLog;
    }

    private void HandleTurnChanged(int turn)
    {
        if (turnNumberText != null) turnNumberText.text = $"Turn {turn:00}";
    }

    // Button labels and key hints come from SkillData.
    private void SetupSkillTexts()
    {
        SetupSkill(attackButton, attackHint, battle.AttackSkill);
        SetupSkill(defendButton, defendHint, battle.DefendSkill);
        SetupSkill(specialButton, specialHint, battle.SpecialSkill);
    }

    private static void SetupSkill(Button button, Text hint, SkillData skill)
    {
        if (skill == null) return;
        var label = button.GetComponentInChildren<Text>();
        if (label != null) label.text = skill.skillName;
        if (hint != null) hint.text = $"[{skill.keyHint}]  {skill.apCost} AP";
    }

    private void HandleStateChanged(BattleState state)
    {
        switch (state)
        {
            case BattleState.Start: turnLabel.text = "BATTLE START"; break;
            case BattleState.PlayerTurn: turnLabel.text = "YOUR TURN"; break;
            case BattleState.EnemyTurn: turnLabel.text = "ENEMY TURN"; break;
            case BattleState.Won: ShowResult("VICTORY", "Continue"); break;
            case BattleState.Lost: ShowResult("DEFEAT", "Retry"); break;
        }
        RefreshButtons();
    }

    private void HandleInputChanged(bool canAct) => RefreshButtons();

    private void HandleAPChanged(int current, int max)
    {
        apText.text = $"AP {current}/{max}";
        for (int i = 0; i < apGems.Length; i++)
            apGems[i].color = i < current ? apOnColor : apOffColor;
        RefreshButtons();
    }

    // A button is usable only on the player's turn and when there is enough AP for it.
    private void RefreshButtons()
    {
        bool canAct = battle.CanPlayerAct;
        attackButton.interactable = canAct && battle.CanAfford(battle.AttackSkill);
        defendButton.interactable = canAct && battle.CanAfford(battle.DefendSkill);
        specialButton.interactable = canAct && battle.CanAfford(battle.SpecialSkill);
        endTurnButton.interactable = canAct;
    }

    private void ShowResult(string title, string buttonText)
    {
        turnLabel.text = title;
        resultButtonLabel.text = buttonText;
        resultButton.gameObject.SetActive(true);
    }

    private void OnResultClicked()
    {
        if (battle.State == BattleState.Won)
            SceneManager.LoadScene(victorySceneName);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private static void UpdateBar(Image fill, Text label, int current, int max)
    {
        fill.fillAmount = max > 0 ? (float)current / max : 0f;
        label.text = $"{current} / {max}";
    }

    private void AddLog(string message)
    {
        logLines.Enqueue(message);
        while (logLines.Count > maxLogLines) logLines.Dequeue();
        logText.text = string.Join("\n", logLines);
    }
}
