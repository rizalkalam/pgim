using System;
using UnityEngine;

public class UnitController : MonoBehaviour
{
    // Raised whenever HP changes (current, max). UI subscribes instead of polling.
    public event Action<int, int> OnHPChanged;
    // Raised once when HP reaches zero.
    public event Action OnDied;

    [Header("Identitas Karakter")]
    public string unitName;
    public bool isBoss = false;

    [Header("Statistik Pertarungan")]
    public int maxHP = 100;
    public int currentHP;
    public int baseDamage = 15;
    public int defense = 5;

    private Animator anim;
    private bool isDefending = false;

    void Awake()
    {
        currentHP = maxHP;
        anim = GetComponent<Animator>();
    }

    // Set stats from data (PlayerData / EnemyData). Safe to call before or after Awake.
    public void ApplyStats(string displayName, int hp, int damage, int def)
    {
        unitName = displayName;
        maxHP = hp;
        currentHP = hp;
        baseDamage = damage;
        defense = def;
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    // Permanent stat bonus from a card. Extra max HP also heals by the same amount.
    public void ApplyCard(StatCard card)
    {
        if (card == null) return;
        maxHP += card.bonusMaxHP;
        currentHP = Mathf.Min(currentHP + card.bonusMaxHP, maxHP);
        baseDamage += card.bonusDamage;
        defense += card.bonusDefense;
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    // Dipanggil saat giliran unit ini menyerang
    public int AttackTarget(UnitController target, float damageMultiplier = 1f)
    {
        SetTriggerIfExists("Attack"); // Memicu animasi Attack di Animator

        int totalDamage = Mathf.RoundToInt(baseDamage * damageMultiplier);
        return target.TakeDamage(totalDamage);
    }

    // Dipanggil saat unit ini memilih aksi bertahan (Defend)
    public void Defend()
    {
        isDefending = true;
    }

    // Reset status bertahan saat giliran unit ini tiba kembali
    public void ResetTurnStatus()
    {
        isDefending = false;
    }

    // Menghitung pengurangan HP saat menerima serangan
    public int TakeDamage(int rawDamage)
    {
        int effectiveDefense = isDefending ? defense * 2 : defense;
        int finalDamage = Mathf.Max(1, rawDamage - effectiveDefense);
        // Damage that only the Defend bonus absorbed (extra defense on top of normal defense).
        LastDamageBlocked = isDefending ? Mathf.Max(1, rawDamage - defense) - finalDamage : 0;

        currentHP -= finalDamage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        OnHPChanged?.Invoke(currentHP, maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            SetTriggerIfExists("Hit"); // Memicu animasi Hit/Recoil
        }

        return finalDamage;
    }

    void Die()
    {
        SetTriggerIfExists("Death"); // Memicu animasi Death/Defeat
        OnDied?.Invoke();
    }

    // Some units (e.g. the player) do not have attack/hit/death clips yet, so skip missing triggers silently.
    private void SetTriggerIfExists(string triggerName)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (var param in anim.parameters)
        {
            if (param.name == triggerName && param.type == AnimatorControllerParameterType.Trigger)
            {
                anim.SetTrigger(triggerName);
                return;
            }
        }
    }

    public bool IsDefending => isDefending;

    // How much damage the last hit lost because this unit was defending (0 if not defending).
    public int LastDamageBlocked { get; private set; }

    public bool IsDead()
    {
        return currentHP <= 0;
    }
}