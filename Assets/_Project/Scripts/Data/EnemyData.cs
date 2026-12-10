using UnityEngine;

[CreateAssetMenu(fileName = "Enemy_New", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string displayName = "Enemy";
    [TextArea] public string description;
    [Min(1)] public int maxHP = 50;
    [Min(0)] public int baseDamage = 8;
    [Min(0)] public int defense = 2;
    [Tooltip("Chance (0-1) that the enemy defends instead of attacking on its turn.")]
    [Range(0f, 1f)] public float defendChance = 0.25f;
}
