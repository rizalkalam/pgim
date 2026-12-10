using UnityEngine;

// Simple enemy decision logic: usually attacks, sometimes defends.
public class EnemyAI : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float defendChance = 0.25f;

    public BattleAction Decide()
    {
        return Random.value < defendChance ? BattleAction.Defend : BattleAction.Attack;
    }
}
