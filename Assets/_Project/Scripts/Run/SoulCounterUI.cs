using UnityEngine;
using UnityEngine.UI;

// Shows the current Soul count in a Text label.
[RequireComponent(typeof(Text))]
public class SoulCounterUI : MonoBehaviour
{
    private Text label;

    void OnEnable()
    {
        label = GetComponent<Text>();
        var run = RunManager.Instance;
        if (run == null) return;
        run.OnSoulsChanged += Refresh;
        Refresh(run.Souls);
    }

    void OnDisable()
    {
        if (RunManager.Instance != null) RunManager.Instance.OnSoulsChanged -= Refresh;
    }

    private void Refresh(int souls) => label.text = souls.ToString();
}
