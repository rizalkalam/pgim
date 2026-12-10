using UnityEngine;
using UnityEngine.SceneManagement;

// Minimal main menu actions: Start -> Battle, Exit.
public class TitleMenu : MonoBehaviour
{
    [SerializeField] private string battleSceneName = "Battle";

    public void StartGame()
    {
        SceneManager.LoadScene(battleSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
