using UnityEngine;

// Simple enemy decision logic: usually attacks, sometimes defends.
public class EnemyAI : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float defendChance = 0.25f;

    // Read the behaviour from data instead of hardcoding it in the scene.
    public void Configure(EnemyData data)
    {
        if (data != null) defendChance = data.defendChance;
    }

    public SkillType Decide()
    {
        return Random.value < defendChance ? SkillType.Defend : SkillType.Attack;
    }
}
