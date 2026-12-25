using UnityEngine;
using UnityEngine.UI;

// LobbyMission map: five level buttons. Locked levels are disabled, the selected one is highlighted.
public class MissionMapUI : MonoBehaviour
{
    [SerializeField] private Button[] levelButtons = new Button[5];
    [SerializeField] private Text selectedLabel;
    [SerializeField] private Color selectedColor = new Color32(0xC9, 0xA2, 0x27, 0xFF);
    [SerializeField] private float selectedScale = 1.25f;

    void OnEnable()
    {
        var run = RunManager.Instance;
        if (run == null) return;
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int index = i;
            levelButtons[i].onClick.RemoveAllListeners();
            levelButtons[i].onClick.AddListener(() => run.SelectLevel(index));
        }
        run.OnLevelSelected += HandleSelected;
        Refresh();
    }

    void OnDisable()
    {
        if (RunManager.Instance != null) RunManager.Instance.OnLevelSelected -= HandleSelected;
    }

    private void HandleSelected(int _) => Refresh();

    private void Refresh()
    {
        var run = RunManager.Instance;
        for (int i = 0; i < levelButtons.Length; i++)
        {
            var b = levelButtons[i];
            bool selected = i == run.SelectedLevelIndex;
            b.interactable = run.IsLevelUnlocked(i);
            b.targetGraphic.color = selected ? selectedColor : Color.white;
            b.transform.localScale = Vector3.one * (selected ? selectedScale : 1f);
        }
        var level = run.CurrentLevel;
        if (selectedLabel != null && level != null)
            selectedLabel.text = $"Level {run.SelectedLevelIndex + 1}: {level.levelName}";
    }
}
