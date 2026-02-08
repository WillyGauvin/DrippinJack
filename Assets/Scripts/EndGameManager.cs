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
        MusicManager.Instance.hasGameEnded = true;
        TimeManager.Instance.SetTarget(0.0f, 0.0f, TimeManager.TimeType.Pause);
        endGamePanel.SetActive(true);
        ShowStats();
        AudioManager.Instance.PlayAt(AudioEvents.Instance.gameEndMusic, Vector3.zero, 0.0f);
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
        List<CarryItem> brokenItems = GameFlowManager.Instance.brokenItems;

        bool allItemsBroken = GameFlowManager.Instance.allItemsBroken;
        bool allItemsDelivered = GameFlowManager.Instance.allItemsDelivered;
        int itemsOffList = 0;
        int itemOffListPoints = 0;
        int otherItems = 0;
        int otherItemsPoints = 0;
        int destroyedItems = 0;
        int destroyedItemsPoints = 0;
        
        foreach(CarryItem item in deliveredItems)
        {
            if (itemsToDeliver.Contains(item))
            {
                itemsOffList++;
                itemOffListPoints += item.points * 2;
            }
            else
            {
                otherItems++;
                otherItemsPoints += item.points;
            }
            
        }
        foreach(CarryItem item in brokenItems)
        {
            if (itemsToDeliver.Contains(item))
            {
                destroyedItems++;
                destroyedItemsPoints += item.points * 2;
            }
            else
            {
                destroyedItems++;
                destroyedItemsPoints += item.points;
            }
        }
        
        bool bonus = itemsOffList == itemsToDeliver.Count;
        itemOffListPoints *= itemsOffList ;
        otherItemsPoints *= otherItems ;
        destroyedItemsPoints *= destroyedItems;
        int totalScore = itemOffListPoints + otherItemsPoints - destroyedItemsPoints;

    
        gameRecap.ShowStats(allItemsBroken, allItemsDelivered, itemsOffList, itemOffListPoints, otherItems, otherItemsPoints, destroyedItems, destroyedItemsPoints, itemsToDeliver.Count, bonus, totalScore);
        //Show how many items they stole
        //How many were on the list
        //Bonus points for getting everything on the list

        //Doesn't affect score
        //Show times fallen
        //Show items broken.
    }
}
