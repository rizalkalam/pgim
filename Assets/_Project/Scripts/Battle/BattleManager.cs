using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Battle state machine. Holds no UI references: the UI listens to the events below.
// Player turn: the player has Action Points (AP) and may use several skills until AP runs out
// or the turn is ended manually. Enemy turn: one action.
public class BattleManager : MonoBehaviour
{
    [Header("Units")]
    [SerializeField] private UnitController player;
    [SerializeField] private UnitController enemy;
    [SerializeField] private EnemyAI enemyAI;

    [Header("Data")]
    [Tooltip("Fallback level when no level was chosen on the map (e.g. when testing the Battle scene alone).")]
    [SerializeField] private LevelData level;
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private PlayerData playerData;
    [SerializeField] private SkillData attackSkill;
    [SerializeField] private SkillData defendSkill;
    [SerializeField] private SkillData specialSkill;
    [Tooltip("Cards applied at the start of the battle (used for testing until the card pick screen exists).")]
    [SerializeField] private List<StatCard> startingCards = new List<StatCard>();

    [Header("Timing")]
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float actionDelay = 1f;

    private SkillData pendingSkill;
    private bool endTurnRequested;
    private bool busy = true;

    public BattleState State { get; private set; }
    public UnitController Player => player;
    public UnitController Enemy => enemy;
    public LevelData Level => level;
    public SkillData AttackSkill => attackSkill;
    public SkillData DefendSkill => defendSkill;
    public SkillData SpecialSkill => specialSkill;

    // Counts player turns, starting at 1 on the first player turn.
    public int TurnNumber { get; private set; }

    public int CurrentAP { get; private set; }
    public int MaxAP => playerData != null ? playerData.maxAP : 3;

    // True only while the player may pick an action (buttons are enabled by this).
    public bool CanPlayerAct => State == BattleState.PlayerTurn && !busy;
    public bool CanAfford(SkillData skill) => skill != null && skill.apCost <= CurrentAP;

    public event Action<BattleState> OnStateChanged;
    public event Action<bool> OnPlayerInputChanged;
    public event Action<int, int> OnAPChanged;
    public event Action<int> OnTurnChanged;
    public event Action<string> OnLog;
    // Raised after an action is resolved: actor, target, skill used (never null), type.
    public event Action<UnitController, UnitController, SkillData, SkillType> OnActionPerformed;

    void Awake()
    {
        // The level chosen on the map wins over the scene default.
        if (RunManager.Instance != null && RunManager.Instance.CurrentLevel != null)
            level = RunManager.Instance.CurrentLevel;
        ApplyBackground();

        // Stats come from data, not from values typed into the scene.
        if (playerData != null)
            player.ApplyStats(playerData.displayName, playerData.maxHP, playerData.baseDamage, playerData.defense);
        foreach (var card in startingCards) player.ApplyCard(card);
        // Upgrades bought in the lobby
        if (RunManager.Instance != null)
            foreach (var card in RunManager.Instance.OwnedCards) player.ApplyCard(card);

        if (level != null && level.enemy != null)
        {
            var e = level.enemy;
            enemy.ApplyStats(e.displayName, e.maxHP, e.baseDamage, e.defense);
            enemyAI.Configure(e);
        }
    }

    // Swaps the background sprite and rescales it so it covers the same world width as the scene's original.
    private void ApplyBackground()
    {
        if (backgroundRenderer == null || level == null || level.background == null) return;
        var old = backgroundRenderer.sprite;
        if (old == null || old == level.background) return;
        float worldWidth = old.bounds.size.x * backgroundRenderer.transform.localScale.x;
        float scale = worldWidth / level.background.bounds.size.x;
        backgroundRenderer.sprite = level.background;
        backgroundRenderer.transform.localScale = new Vector3(scale, scale, 1f);
    }

    void Start()
    {
        StartCoroutine(Run());
    }

    // Called by UI buttons / keyboard. Ignored unless it is the player's turn and AP is enough.
    public void PlayerUseSkill(SkillData skill)
    {
        if (!CanPlayerAct || !CanAfford(skill)) return;
        pendingSkill = skill;
        busy = true;
        OnPlayerInputChanged?.Invoke(false);
    }

    public void PlayerEndTurn()
    {
        if (!CanPlayerAct) return;
        endTurnRequested = true;
        busy = true;
        OnPlayerInputChanged?.Invoke(false);
    }

    private IEnumerator Run()
    {
        SetState(BattleState.Start);
        OnPlayerInputChanged?.Invoke(false);
        Log($"{NameOf(enemy)} appears!");
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Player turn: spend AP on as many skills as wanted
            player.ResetTurnStatus();
            TurnNumber++;
            OnTurnChanged?.Invoke(TurnNumber);
            SetAP(MaxAP);
            SetState(BattleState.PlayerTurn);

            while (true)
            {
                pendingSkill = null;
                endTurnRequested = false;
                busy = false;
                OnPlayerInputChanged?.Invoke(true);
                yield return new WaitUntil(() => pendingSkill != null || endTurnRequested);

                if (endTurnRequested)
                {
                    Log($"{NameOf(player)} ends the turn.");
                    break;
                }

                SetAP(CurrentAP - pendingSkill.apCost);
                yield return Perform(player, enemy, pendingSkill.type, pendingSkill.damageMultiplier, pendingSkill);
                if (enemy.IsDead())
                {
                    Log($"{NameOf(enemy)} is defeated!");
                    if (RunManager.Instance != null)
                    {
                        RunManager.Instance.AddSouls(RunManager.WinReward);
                        RunManager.Instance.CompleteCurrentLevel();
                        Log($"+{RunManager.WinReward} Souls");
                    }
                    SetState(BattleState.Won);
                    yield break;
                }
                if (CurrentAP <= 0) break;
            }
            OnPlayerInputChanged?.Invoke(false);

            // Enemy turn: one action
            enemy.ResetTurnStatus();
            SetState(BattleState.EnemyTurn);
            yield return new WaitForSeconds(actionDelay);

            yield return Perform(enemy, player, enemyAI.Decide(), 1f, null);
            if (player.IsDead())
            {
                Log($"{NameOf(player)} has fallen...");
                SetState(BattleState.Lost);
                yield break;
            }
        }
    }

    private IEnumerator Perform(UnitController actor, UnitController target, SkillType type, float multiplier, SkillData skill)
    {
        string who = NameOf(actor);
        bool special = skill != null && skill != attackSkill && skill != defendSkill;
        string prefix = special ? $"{who} uses {skill.skillName}! " : string.Empty;

        if (type == SkillType.Attack)
        {
            bool targetWasDefending = target.IsDefending;
            int damage = actor.AttackTarget(target, multiplier);
            if (targetWasDefending)
                Log($"{prefix}{who} attacks, but {NameOf(target)} guards! Takes {damage} damage ({target.LastDamageBlocked} blocked).");
            else
                Log($"{prefix}{who} deals {damage} damage to {NameOf(target)}.");
        }
        else
        {
            actor.Defend();
            Log($"{prefix}{who} defends.");
        }
        // Enemies pass no SkillData, so fall back to the basic skill of that type.
        var used = skill != null ? skill : (type == SkillType.Attack ? attackSkill : defendSkill);
        OnActionPerformed?.Invoke(actor, target, used, type);
        yield return new WaitForSeconds(actionDelay);
    }

    private void SetState(BattleState newState)
    {
        State = newState;
        OnStateChanged?.Invoke(newState);
    }

    private void SetAP(int value)
    {
        CurrentAP = Mathf.Max(0, value);
        OnAPChanged?.Invoke(CurrentAP, MaxAP);
    }

    private void Log(string message) => OnLog?.Invoke(message);

    private static string NameOf(UnitController unit)
    {
        return string.IsNullOrEmpty(unit.unitName) ? unit.name : unit.unitName;
    }
}
