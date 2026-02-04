using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }

    [SerializeField] private GameObject pauseMenu;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        pauseMenu.SetActive(false);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex > 1)
            Resume();

        if (EventSystem.current == null)
        {
            Debug.LogError("No eventsystem active in scene");
        }

        pauseMenu.SetActive(false);
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);

        TimeManager.Instance.SetTarget(1.0f, 0.0f, TimeManager.TimeType.Pause);
    }
    public void Pause()
    {
        TimeManager.Instance.SetTarget(0.0f, 0.0f, TimeManager.TimeType.Pause);

        pauseMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
