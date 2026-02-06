using System.Collections;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button start, testLevels, settings, credits, quit;

    [SerializeField] private GameObject settingsMenu;

    [SerializeField] private GameObject creditsMenu;

    [SerializeField] private GameObject testLevelsMenu;

    [SerializeField] private AudioSource menuMusic;

    private void Awake()
    {
#if UNITY_WEBGL
       quit.gameObject.SetActive(false);
#endif
#if !DEVELOPMENT_BUILD
        //testLevels.gameObject.SetActive(false);
#endif

        settingsMenu.SetActive(false);
        creditsMenu.SetActive(false);

        TimeManager.Instance.SetTarget(1.0f, 0.0f, TimeManager.TimeType.Pause);
    }

    private void OnEnable()
    {
        start.onClick.AddListener(OnStart);
        testLevels.onClick.AddListener(OnTestLevel);
        settings.onClick.AddListener(OnSettings);
        credits.onClick.AddListener(OnCredits);
        quit.onClick.AddListener(OnQuit);
    }

    private void OnDisable()
    {
        start.onClick.RemoveListener(OnStart);
        testLevels.onClick.RemoveListener(OnTestLevel);
        settings.onClick.RemoveListener(OnSettings);
        credits.onClick.RemoveListener(OnCredits);
        quit.onClick.RemoveListener(OnQuit);
    }

    private void OnStart()
    {
        start.interactable = false;
        testLevels.interactable = false;
        settings.interactable = false;
        credits.interactable = false;
        quit.interactable = false;
        StartCoroutine(StartGame());
    }
    private void OnTestLevel()
    {
        testLevelsMenu.SetActive(true);
    }

    private void OnSettings()
    {
        settingsMenu.SetActive(true);
    }

    private void OnCredits()
    {
        creditsMenu.SetActive(true);
    }

    private void OnQuit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private IEnumerator StartGame()
    {
        float startVolume = menuMusic.volume;

        float t = 0f;

        while (t < 1.0f)
        {
            t += Time.unscaledDeltaTime;
            menuMusic.volume = Mathf.Lerp(startVolume, 0f, t / 1.0f);
            yield return null;
        }

        menuMusic.volume = 0f;
        SceneManager.LoadScene(2);
    }
}
