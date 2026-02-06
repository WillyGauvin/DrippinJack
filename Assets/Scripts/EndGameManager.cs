using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameManager : MonoBehaviour
{
    public static EndGameManager Instance { get; private set; }

    [SerializeField] private Button playAgain, backToMainMenu;

    [SerializeField] private GameObject endGamePanel;

    [SerializeField] private GameRecapMenu gameRecap;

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
        MusicManager.Instance.LoadSceneWithFade(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnBackToMenu()
    {
        MusicManager.Instance.LoadSceneWithFade(SceneManager.GetActiveScene().buildIndex - 1);
    }

    private void ShowStats()
    {
        List<CarryItem> itemsToDeliver = GameFlowManager.Instance.itemsToDeliver;
        List<CarryItem> deliveredItems = GameFlowManager.Instance.deliveredItems;

        int itemsOffList = 0;
        int otherItems = 0;
        foreach(CarryItem item in deliveredItems)
        {
            if (itemsToDeliver.Contains(item))
            {
                itemsOffList++;
            }
            else
            {
                otherItems++;
            }
        }

        bool bonus = itemsOffList == itemsToDeliver.Count;

        gameRecap.ShowStats(itemsOffList, otherItems, itemsToDeliver.Count, bonus, 500);
        //Show how many items they stole
        //How many were on the list
        //Bonus points for getting everything on the list

        //Doesn't affect score
        //Show times fallen
        //Show items broken.
    }
}
