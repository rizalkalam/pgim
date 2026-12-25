using UnityEngine;

// Permanent (for one run) stat upgrade the player picks after a room is cleared.
[CreateAssetMenu(fileName = "Card_New", menuName = "Game/Stat Card")]
public class StatCard : ScriptableObject
{
    public string cardName = "Card";
    public Sprite icon;
    [TextArea] public string description;
    public int bonusMaxHP;
    public int bonusDamage;
    public int bonusDefense;
    [Tooltip("Souls needed to buy this card in the lobby.")]
    public int soulCost = 300;
}
