using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button resume, settings, restartLevel, backToMenu, quit;

    [SerializeField] private GameObject settingsMenu;

    [SerializeField] private Popup popup;

    private void Awake()
    {
#if UNITY_WEBGL
        quit.gameObject.SetActive(false);
#endif
        settingsMenu.SetActive(false);
        popup.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        resume.onClick.AddListener(OnResume);
        settings.onClick.AddListener(OnSettings);
        restartLevel.onClick.AddListener(OnRestartLevel);
        backToMenu.onClick.AddListener(OnBackToMenu);
        quit.onClick.AddListener(OnQuit);
    }

    private void OnDisable()
    {
        resume.onClick.RemoveListener(OnResume);
        settings.onClick.RemoveListener(OnSettings);
        restartLevel.onClick.RemoveListener(OnRestartLevel);
        backToMenu.onClick.RemoveListener(OnBackToMenu);
        quit.onClick.RemoveListener(OnQuit);
    }

    private void OnResume()
    {
        MenuManager.Instance.Resume();
    }

    private void OnSettings()
    {
        settingsMenu.SetActive(true);
    }
    private void OnRestartLevel()
    {
        popup.Show("Restart?\nYou will lose all progresss...",
            () => MusicManager.Instance.LoadSceneWithFade(SceneManager.GetActiveScene().buildIndex),
            () => Debug.Log("Restart Canceled")); ;
    }

    private void OnBackToMenu()
    {
        popup.Show("Return to main menu?\nYou will lose all progresss...",
            () => MusicManager.Instance.LoadSceneWithFade(SceneManager.GetActiveScene().buildIndex - 1),
            () => Debug.Log("OnBack Canceled"));
    }

    private void OnQuit()
    {
        popup.Show("Quit to Desktop?",
            () => MenuManager.Instance.QuitGame(),
            () => Debug.Log("Quit Canceled"));
    }
}
