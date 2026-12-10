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

    [Header("Effect")]
    [Tooltip("Frames played when the skill is used (one sprite sheet row).")]
    public Sprite[] effectFrames;
    [Tooltip("Optional second effect played shortly after, e.g. a hit burst.")]
    public Sprite[] impactFrames;
    [Tooltip("True: effect appears on the user (e.g. Defend). False: on the target.")]
    public bool effectOnUser;
    [Min(0.1f)] public float effectScale = 1f;
    [Min(1f)] public float effectFps = 14f;
}
