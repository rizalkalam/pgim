using UnityEngine;

[CreateAssetMenu(fileName = "Player_New", menuName = "Game/Player Data")]
public class PlayerData : ScriptableObject
{
    public string displayName = "Mortal Soul";
    [Min(1)] public int maxHP = 120;
    [Min(0)] public int baseDamage = 14;
    [Min(0)] public int defense = 3;
    [Tooltip("Action points the player gets at the start of every turn.")]
    [Min(1)] public int maxAP = 3;
}
