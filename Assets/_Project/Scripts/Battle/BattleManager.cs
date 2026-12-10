using System;
using System.Collections;
using UnityEngine;

// Battle state machine. Holds no UI references: the UI listens to the events below.
public class BattleManager : MonoBehaviour
{
    [SerializeField] private UnitController player;
    [SerializeField] private UnitController enemy;
    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float actionDelay = 1f;

    private BattleAction? pendingAction;

    public BattleState State { get; private set; }
    public UnitController Player => player;
    public UnitController Enemy => enemy;

    // True only while the player may pick an action (action buttons are enabled by this).
    public bool CanPlayerAct => State == BattleState.PlayerTurn && !pendingAction.HasValue;

    public event Action<BattleState> OnStateChanged;
    public event Action<bool> OnPlayerInputChanged;
    public event Action<string> OnLog;

    void Start()
    {
        StartCoroutine(Run());
    }

    // Called by UI buttons. Ignored unless it is the player's turn.
    public void PlayerAttack() => TryQueuePlayerAction(BattleAction.Attack);
    public void PlayerDefend() => TryQueuePlayerAction(BattleAction.Defend);

    private void TryQueuePlayerAction(BattleAction action)
    {
        if (!CanPlayerAct) return;
        pendingAction = action;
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
            // Player turn
            player.ResetTurnStatus();
            pendingAction = null;
            SetState(BattleState.PlayerTurn);
            OnPlayerInputChanged?.Invoke(true);
            yield return new WaitUntil(() => pendingAction.HasValue);

            yield return Perform(player, enemy, pendingAction.Value);
            if (enemy.IsDead())
            {
                Log($"{NameOf(enemy)} is defeated!");
                SetState(BattleState.Won);
                yield break;
            }

            // Enemy turn
            enemy.ResetTurnStatus();
            SetState(BattleState.EnemyTurn);
            yield return new WaitForSeconds(actionDelay);

            yield return Perform(enemy, player, enemyAI.Decide());
            if (player.IsDead())
            {
                Log($"{NameOf(player)} has fallen...");
                SetState(BattleState.Lost);
                yield break;
            }
        }
    }

    private IEnumerator Perform(UnitController actor, UnitController target, BattleAction action)
    {
        if (action == BattleAction.Attack)
        {
            int damage = actor.AttackTarget(target);
            Log($"{NameOf(actor)} deals {damage} damage to {NameOf(target)}.");
        }
        else
        {
            actor.Defend();
            Log($"{NameOf(actor)} defends.");
        }
        yield return new WaitForSeconds(actionDelay);
    }

    private void SetState(BattleState newState)
    {
        State = newState;
        OnStateChanged?.Invoke(newState);
    }

    private void Log(string message) => OnLog?.Invoke(message);

    private static string NameOf(UnitController unit)
    {
        return string.IsNullOrEmpty(unit.unitName) ? unit.name : unit.unitName;
    }
}
