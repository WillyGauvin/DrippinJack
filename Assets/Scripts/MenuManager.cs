using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private GameObject pauseMenu;
    private GameObject settingsMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetMenus();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ResetMenus()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
    }

    public void OpenSettingsMenu()
    {
        ResetMenus();
        settingsMenu.SetActive(true);
    }

    public void Pause()
    {
        Time.timeScale = 0.0f;
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
