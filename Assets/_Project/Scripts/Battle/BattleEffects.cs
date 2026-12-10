using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Plays the sprite-sheet effects of a skill (slash, hit burst, skill burst, guard sparkle).
// Listens to BattleManager so battle logic never depends on presentation.
public class BattleEffects : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private int sortingOrder = 50;
    [Tooltip("Delay before the impact effect starts after the main effect.")]
    [SerializeField] private float impactDelay = 0.18f;
    [Header("Guard (Defend) aura")]
    [SerializeField] private Color guardTint = new Color(0.72f, 1f, 0.96f, 1f);
    [SerializeField, Range(0f, 1f)] private float auraAlpha = 0.5f;

    private class Guard
    {
        public GameObject aura;
        public SpriteRenderer unitRenderer;
    }

    private readonly Dictionary<UnitController, Guard> guards = new Dictionary<UnitController, Guard>();

    private void OnEnable()
    {
        if (battle != null)
        {
            battle.OnActionPerformed += HandleAction;
            battle.OnStateChanged += HandleStateChanged;
        }
    }

    private void OnDisable()
    {
        if (battle != null)
        {
            battle.OnActionPerformed -= HandleAction;
            battle.OnStateChanged -= HandleStateChanged;
        }
    }

    private void HandleStateChanged(BattleState state)
    {
        if (state != BattleState.Won && state != BattleState.Lost) return;
        StopCoroutines();
        var am = AudioManager.instance;
        if (am != null)
        {
            am.StopDefendSFX();
            am.sfxSource.Stop();
        }
    }

    private void StopCoroutines() => StopAllCoroutines();

    private void Update()
    {
        // Remove the guard aura and tint as soon as the unit stops defending.
        if (guards.Count == 0) return;
        List<UnitController> done = null;
        foreach (var pair in guards)
        {
            if (pair.Key != null && pair.Key.IsDefending && !pair.Key.IsDead()) continue;
            if (done == null) done = new List<UnitController>();
            done.Add(pair.Key);
        }
        if (done == null) return;
        foreach (var unit in done) ClearGuard(unit);
    }

    private void HandleAction(UnitController actor, UnitController target, SkillData skill, SkillType type)
    {
        if (skill == null) return;
        var subject = skill.effectOnUser ? actor : target;
        if (subject == null) return;

        PlayActionSFX(skill, type, actor);

        // Mirror when the enemy is the actor so slashes sweep toward the player.
        bool flip = actor == battle.Enemy;
        Play(skill.effectFrames, subject, skill, flip, 0f);

        // Attacking a defending unit: show a guard flash instead of the red hit burst.
        var guardSkill = battle.DefendSkill;
        bool blocked = type == SkillType.Attack && target != null && target.IsDefending
                       && guardSkill != null && guardSkill.effectFrames != null && guardSkill.effectFrames.Length > 0;
        if (blocked)
        {
            Play(guardSkill.effectFrames, target, guardSkill, false, impactDelay);
            var amBlock = AudioManager.instance;
            if (amBlock != null) StartCoroutine(PlaySFXDelayed(amBlock.defendShieldSFX, impactDelay));
        }
        else Play(skill.impactFrames, subject, skill, flip, impactDelay);

        if (skill.lingerWhileActive && type == SkillType.Defend) StartGuard(actor, skill);
    }

    private void PlayActionSFX(SkillData skill, SkillType type, UnitController actor)
    {
        var am = AudioManager.instance;
        if (am == null) return;

        bool isSpecial = skill != battle.AttackSkill && skill != battle.DefendSkill;
        if (isSpecial)
            am.PlaySFX(am.osirisSkillSFX);
        else if (type == SkillType.Attack)
            am.PlaySFX(am.swordSlashSFX);
        else
        {
            float dur = skill.effectFrames != null && skill.effectFrames.Length > 0 && skill.effectFps > 0f
                ? skill.effectFrames.Length / skill.effectFps
                : 1f;
            am.PlayDefendSFX(am.defendShieldSFX, dur);
        }
    }

    private IEnumerator PlaySFXDelayed(AudioClip clip, float delay)
    {
        if (clip == null) yield break;
        yield return new WaitForSeconds(delay);
        var am = AudioManager.instance;
        if (am != null) am.PlaySFX(clip);
    }

    private void Play(Sprite[] frames, UnitController subject, SkillData skill, bool flip, float delay)
    {
        if (frames == null || frames.Length == 0) return;
        StartCoroutine(PlayRoutine(frames, subject, skill, flip, delay));
    }

    private IEnumerator PlayRoutine(Sprite[] frames, UnitController subject, SkillData skill, bool flip, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        if (subject == null) yield break;

        var go = CreateEffectObject("Effect", subject, frames[0], skill, out var sr);
        sr.flipX = flip;

        float frameTime = 1f / skill.effectFps;
        foreach (var frame in frames)
        {
            sr.sprite = frame;
            yield return new WaitForSeconds(frameTime);
        }
        Destroy(go);
    }

    // Builds the effect object, centered on the unit or standing on its feet and scaled to its height.
    private GameObject CreateEffectObject(string objectName, UnitController subject, Sprite first, SkillData skill, out SpriteRenderer sr)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(transform, false);

        var unitRenderer = subject.GetComponentInChildren<SpriteRenderer>();
        Bounds bounds = unitRenderer != null ? unitRenderer.bounds : new Bounds(subject.transform.position, Vector3.one);
        float scale = skill.effectScale;
        Vector3 position = bounds.center;

        if (skill.anchorToFeet)
        {
            float cellHeight = Mathf.Max(0.01f, first.bounds.size.y);
            scale = bounds.size.y / cellHeight * skill.effectScale;
            position = new Vector3(bounds.center.x, bounds.min.y + cellHeight * scale * 0.5f, 0f);
        }
        position.z = 0f;

        go.transform.position = position;
        go.transform.localScale = Vector3.one * scale;
        sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        return go;
    }

    private void StartGuard(UnitController unit, SkillData skill)
    {
        ClearGuard(unit);
        var guard = new Guard { unitRenderer = unit.GetComponentInChildren<SpriteRenderer>() };
        guards[unit] = guard;
        StartCoroutine(GuardRoutine(unit, skill, guard));
    }

    private IEnumerator GuardRoutine(UnitController unit, SkillData skill, Guard guard)
    {
        // Let the one-shot burst finish, then keep a soft looping aura until the guard ends.
        yield return new WaitForSeconds(skill.effectFrames.Length / skill.effectFps);
        if (!guards.TryGetValue(unit, out var current) || current != guard) yield break;

        if (guard.unitRenderer != null) guard.unitRenderer.color = guardTint;

        var loop = new List<Sprite>();
        for (int i = 1; i < skill.effectFrames.Length - 1; i++) loop.Add(skill.effectFrames[i]);
        if (loop.Count == 0) yield break;

        guard.aura = CreateEffectObject("GuardAura", unit, loop[0], skill, out var sr);
        sr.color = new Color(1f, 1f, 1f, auraAlpha);

        float frameTime = 1f / (skill.effectFps * 0.6f);
        int index = 0;
        while (guard.aura != null)
        {
            sr.sprite = loop[index % loop.Count];
            index++;
            yield return new WaitForSeconds(frameTime);
        }
    }

    private void ClearGuard(UnitController unit)
    {
        if (unit == null || !guards.TryGetValue(unit, out var guard)) return;
        if (guard.aura != null) Destroy(guard.aura);
        if (guard.unitRenderer != null) guard.unitRenderer.color = Color.white;
        guards.Remove(unit);
        var am = AudioManager.instance;
        if (am != null) am.StopDefendSFX();
    }
}
