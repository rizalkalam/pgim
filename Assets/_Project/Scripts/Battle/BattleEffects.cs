using System.Collections;
using UnityEngine;

// Plays the sprite-sheet effects of a skill (slash, hit burst, skill burst, guard sparkle).
// Listens to BattleManager so battle logic never depends on presentation.
public class BattleEffects : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private int sortingOrder = 50;
    [Tooltip("Delay before the impact effect starts after the main effect.")]
    [SerializeField] private float impactDelay = 0.18f;

    private void OnEnable()
    {
        if (battle != null) battle.OnActionPerformed += HandleAction;
    }

    private void OnDisable()
    {
        if (battle != null) battle.OnActionPerformed -= HandleAction;
    }

    private void HandleAction(UnitController actor, UnitController target, SkillData skill, SkillType type)
    {
        if (skill == null) return;
        var subject = skill.effectOnUser ? actor : target;
        if (subject == null) return;

        Vector3 position = CenterOf(subject);
        // Mirror when the enemy is the actor so slashes sweep toward the player.
        bool flip = actor == battle.Enemy;

        Play(skill.effectFrames, position, skill, flip, 0f);
        Play(skill.impactFrames, position, skill, flip, impactDelay);
    }

    private void Play(Sprite[] frames, Vector3 position, SkillData skill, bool flip, float delay)
    {
        if (frames == null || frames.Length == 0) return;
        StartCoroutine(PlayRoutine(frames, position, skill.effectScale, skill.effectFps, flip, delay));
    }

    private IEnumerator PlayRoutine(Sprite[] frames, Vector3 position, float scale, float fps, bool flip, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        var go = new GameObject("Effect");
        go.transform.SetParent(transform, false);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * scale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        sr.flipX = flip;

        float frameTime = 1f / fps;
        foreach (var frame in frames)
        {
            sr.sprite = frame;
            yield return new WaitForSeconds(frameTime);
        }
        Destroy(go);
    }

    private static Vector3 CenterOf(UnitController unit)
    {
        var sr = unit.GetComponentInChildren<SpriteRenderer>();
        Vector3 center = sr != null ? sr.bounds.center : unit.transform.position;
        center.z = 0f;
        return center;
    }
}
