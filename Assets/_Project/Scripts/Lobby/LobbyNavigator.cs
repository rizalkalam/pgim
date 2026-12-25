using UnityEngine;
using UnityEngine.SceneManagement;

// Scene navigation for the lobby screens (LobbyMission = map, LobbyPrepare = upgrade).
// Buttons call these methods through persistent UnityEvents.
public class LobbyNavigator : MonoBehaviour
{
    [SerializeField] private string missionScene = "LobbyMission";
    [SerializeField] private string prepareScene = "LobbyPrepare";
    [SerializeField] private string battleScene = "Battle";
    [SerializeField] private string menuScene = "MainMenu";

    public void GoToMission() => SceneManager.LoadScene(missionScene);
    public void GoToPrepare() => SceneManager.LoadScene(prepareScene);
    public void StartJourney() => SceneManager.LoadScene(battleScene);
    public void GoToMainMenu() => SceneManager.LoadScene(menuScene);
}
