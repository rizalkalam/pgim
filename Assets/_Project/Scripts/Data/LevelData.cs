using UnityEngine;

[CreateAssetMenu(fileName = "Level_New", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public string levelName = "Level";
    [Tooltip("Short label shown in the HUD, e.g. SECTOR I")]
    public string sectorLabel = "SECTOR I";
    public EnemyData enemy;
    public Sprite background;
}
