using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameManager : MonoBehaviour
{
    public static EndGameManager Instance { get; private set; }

    [SerializeField] private Button playAgain, backToMainMenu;

    [SerializeField] private GameObject endGamePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        endGamePanel.SetActive(false);
    }

    public void EndGame()
    {
        TimeManager.Instance.SetTarget(0.0f, 0.0f, TimeManager.TimeType.Pause);
        endGamePanel.SetActive(true);
        ShowStats();
    }

    private void OnEnable()
    {
        playAgain.onClick.AddListener(OnPlayAgain);
        backToMainMenu.onClick.AddListener(OnBackToMenu);
    }

    private void OnDisable()
    {
        playAgain.onClick.RemoveListener(OnPlayAgain);
        backToMainMenu.onClick.RemoveListener(OnBackToMenu);
    }

    private void OnPlayAgain()
    {
        TimeManager.Instance.SetTarget(1.0f, 0.0f, TimeManager.TimeType.Pause);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnBackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void ShowStats()
    {
        //Show how many items they stole
        //How many were on the list
        //Bonus points for getting everything on the list

        //Doesn't affect score
        //Show times fallen
        //Show items broken.
    }
}
