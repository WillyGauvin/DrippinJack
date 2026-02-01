using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button start, testLevels, settings, quit;

    [SerializeField] private GameObject settingsMenu;

    [SerializeField] private GameObject testLevelsMenu;

    private void Awake()
    {
#if UNITY_WEBGL
       quit.gameObject.SetActive(false);
#endif
#if !DEVELOPMENT_BUILD
        //testLevels.gameObject.SetActive(false);
#endif

        settingsMenu.SetActive(false);
    }

    private void OnEnable()
    {
        start.onClick.AddListener(OnStart);
        testLevels.onClick.AddListener(OnTestLevel);
        settings.onClick.AddListener(OnSettings);
        quit.onClick.AddListener(OnQuit);
    }

    private void OnDisable()
    {
        start.onClick.RemoveListener(OnStart);
        testLevels.onClick.RemoveListener(OnTestLevel);
        settings.onClick.RemoveListener(OnSettings);
        quit.onClick.RemoveListener(OnQuit);
    }

    private void OnStart()
    {
        start.interactable = false;

        SceneManager.LoadScene(2);
    }
    private void OnTestLevel()
    {
        testLevelsMenu.SetActive(true);
    }

    private void OnSettings()
    {
        settingsMenu.SetActive(true);
    }

    private void OnQuit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
