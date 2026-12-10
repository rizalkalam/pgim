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

    [Header("Result button (Retry / Main Menu)")]
    [SerializeField] private Button resultButton;
    [SerializeField] private Text resultButtonLabel;
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("HP bars")]
    [SerializeField] private Image playerHpFill;
    [SerializeField] private Text playerHpText;
    [SerializeField] private Image enemyHpFill;
    [SerializeField] private Text enemyHpText;

    [Header("Labels")]
    [SerializeField] private Text turnLabel;
    [SerializeField] private Text logText;
    [SerializeField] private int maxLogLines = 4;

    private readonly Queue<string> logLines = new Queue<string>();

    void Start()
    {
        attackButton.onClick.AddListener(battle.PlayerAttack);
        defendButton.onClick.AddListener(battle.PlayerDefend);
        resultButton.onClick.AddListener(OnResultClicked);
        resultButton.gameObject.SetActive(false);

        battle.OnStateChanged += HandleStateChanged;
        battle.OnPlayerInputChanged += SetActionButtons;
        battle.OnLog += AddLog;
        battle.Player.OnHPChanged += (cur, max) => UpdateBar(playerHpFill, playerHpText, cur, max);
        battle.Enemy.OnHPChanged += (cur, max) => UpdateBar(enemyHpFill, enemyHpText, cur, max);

        UpdateBar(playerHpFill, playerHpText, battle.Player.currentHP, battle.Player.maxHP);
        UpdateBar(enemyHpFill, enemyHpText, battle.Enemy.currentHP, battle.Enemy.maxHP);
        SetActionButtons(false);
        logText.text = string.Empty;
    }

    void OnDestroy()
    {
        if (battle == null) return;
        battle.OnStateChanged -= HandleStateChanged;
        battle.OnPlayerInputChanged -= SetActionButtons;
        battle.OnLog -= AddLog;
    }

    private void HandleStateChanged(BattleState state)
    {
        switch (state)
        {
            case BattleState.Start: turnLabel.text = "BATTLE START"; break;
            case BattleState.PlayerTurn: turnLabel.text = "YOUR TURN"; break;
            case BattleState.EnemyTurn: turnLabel.text = "ENEMY TURN"; break;
            case BattleState.Won: ShowResult("VICTORY", "Main Menu"); break;
            case BattleState.Lost: ShowResult("DEFEAT", "Retry"); break;
        }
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
            SceneManager.LoadScene(menuSceneName);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Action buttons are interactable only while the player can act.
    private void SetActionButtons(bool canAct)
    {
        attackButton.interactable = canAct;
        defendButton.interactable = canAct;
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
