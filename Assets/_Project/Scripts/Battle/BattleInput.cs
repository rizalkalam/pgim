using UnityEngine;
using UnityEngine.InputSystem;

// Keyboard shortcuts shown in the UI: A = Attack, S = Defend, D = Skills, Enter/Space = End Turn.
// (W is reserved for Divine Intervention, added in a later stage.) Mouse clicks use the UI buttons.
public class BattleInput : MonoBehaviour
{
    [SerializeField] private BattleManager battle;

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.aKey.wasPressedThisFrame) battle.PlayerUseSkill(battle.AttackSkill);
        if (keyboard.sKey.wasPressedThisFrame) battle.PlayerUseSkill(battle.DefendSkill);
        if (keyboard.dKey.wasPressedThisFrame) battle.PlayerUseSkill(battle.SpecialSkill);
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) battle.PlayerEndTurn();
    }
}
