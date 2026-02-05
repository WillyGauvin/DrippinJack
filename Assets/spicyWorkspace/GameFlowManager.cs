using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{   
    public UIManager uiManager;

    public static GameFlowManager Instance { get; private set; }
    [Header("Game State")]
    public bool isGameOver = false;
    public bool escaped = false;
    public bool isGameStarted = false;

    [Header("Score")]
    [SerializeField]public float totalPoints =  0f;

    [Header("Time Settings")]
    [SerializeField]public float timeLimit = 420f;
    [SerializeField]public bool timerRunning = false;

    [Header("Heist Items")]
    public List<CarryItem> itemsToDeliver = new ();
    public List<CarryItem> deliveredItems = new ();
    public List<CarryItem> brokenItems = new ();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        foreach (var item in Object.FindObjectsByType<CarryItem>(FindObjectsSortMode.None))
        {
            if (item.heistItem)
                itemsToDeliver.Add(item);
        }

        PushTimerToUI();
        PushScoreToUI();
        PushInitialItemListToUI();
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!isGameOver || timerRunning)
        {
            TimerUpdate(Time.deltaTime);
        }
    }

    // Handle timer updates
    public void StartTimer()
    {
        timerRunning = true;
        isGameStarted = true;
        PushTimerToUI();

    }

    public void StopTimer()
    {
        timerRunning = false;
        PushTimerToUI();
    }

    private void TimerUpdate(float deltaTime)
    {   
       timeLimit -= deltaTime;
        if (timeLimit < 0f) timeLimit = 0f;

        PushTimerToUI();
        if(timeLimit <= 0f)
        {
            timerRunning = false;
            isGameOver = true;
            // Trigger Game Over Sequence
        }

    
    }

    private void PushTimerToUI()
    {
        if(uiManager != null)
        {
            bool alarmSoon = timeLimit <= 30f && timeLimit > 0f;
            uiManager.SetTimer(timeLimit, alarmSoon, timerRunning);
        }
    }
    
    //Handle score updates
    public void AddScore(float points)
    {
        
        PushScoreToUI();
    } 

    private void PushScoreToUI()
    {
        if(uiManager != null)
        {
            uiManager.SetScore(totalPoints);
        }
    }

    // Handle Heist Item List Updates
    private string BuildItemListString()
    {
        StringBuilder itemListBuilder = new StringBuilder();
        foreach(CarryItem item in itemsToDeliver)
        {
            itemListBuilder.AppendLine("- " + item.gameObject.name + "\n");
        }
        return itemListBuilder.ToString();
    }

    private string UpdateItemListString()
    {   
        StringBuilder currentText = new StringBuilder();
        foreach(CarryItem item in itemsToDeliver)
        {
            if(deliveredItems.Contains(item))
            {
                currentText.AppendLine("- <s>" + item.gameObject.name + "</s>" + "\n");
                
            }
            else
            {
                currentText.AppendLine("- " + item.gameObject.name + "\n");
            }

        }

        return currentText.ToString();
    }

    private void PushInitialItemListToUI()
    {
        uiManager.SetItemList(BuildItemListString());
    }

    private void PushUpdatedItemListToUI()
    {
        uiManager.SetItemList(UpdateItemListString());
    }

    public void UnregisterItem(CarryItem item)
    {   
        if(item == null) return;
        if(deliveredItems.Contains(item)) return;

        deliveredItems.Add(item);
        float earnedPoints;
        
        if(itemsToDeliver.Contains(item)){

            earnedPoints = item.points * 5;
            
        }
        else
        {
            earnedPoints = item.points;
        }

        PushUpdatedItemListToUI();
        if(item.isBroken) 
        {
            brokenItems.Add(item);
            return;
        }
        else
        {
            totalPoints += earnedPoints;
            AddScore(earnedPoints);
            
        }
            
    }



    



}
