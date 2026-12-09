using UnityEngine;

public class UnitController : MonoBehaviour
{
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

    // Dipanggil saat giliran unit ini menyerang
    public int AttackTarget(UnitController target, float damageMultiplier = 1f)
    {
        if (anim != null)
        {
            anim.SetTrigger("Attack"); // Memicu animasi Attack di Animator
        }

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

        currentHP -= finalDamage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            if (anim != null)
            {
                anim.SetTrigger("Hit"); // Memicu animasi Hit/Recoil
            }
        }

        return finalDamage;
    }

    void Die()
    {
        if (anim != null)
        {
            anim.SetTrigger("Death"); // Memicu animasi Death/Defeat
        }
    }

    public bool IsDead()
    {
        return currentHP <= 0;
    }
}