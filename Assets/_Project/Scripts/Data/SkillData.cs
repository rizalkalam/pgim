using UnityEngine;

// What a skill does when used. Enemies only use Attack/Defend; the player can use any skill.
public enum SkillType
{
    Attack,
    Defend
}

[CreateAssetMenu(fileName = "Skill_New", menuName = "Game/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName = "Skill";
    public Sprite icon;
    public SkillType type = SkillType.Attack;
    [Min(0)] public int apCost = 1;
    [Min(0f)] public float damageMultiplier = 1f;
    [Tooltip("Keyboard hint shown in the UI, e.g. A, S, D")]
    public string keyHint = "A";
    [TextArea] public string description;
}
