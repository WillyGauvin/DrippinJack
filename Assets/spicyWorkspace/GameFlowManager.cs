using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{   
    public UIManager uiManager;

    public static GameFlowManager Instance { get; private set; }
    [Header("Game State")]
    public bool isGameOver = false;
    public bool escaped = false;
    public bool isGameStarted = false;
    public bool allItemsBroken = false;
    public bool allItemsDelivered = false;

    [Header("Score")]
    [SerializeField]public float totalPoints =  0f;

    [Header("Time Settings")]
    [SerializeField]public float timeLimit = 420f;

    [Header("Heist Items")]
    public List<CarryItem> itemsToDeliver = new ();
    public List<CarryItem> deliveredItems = new ();
    public List<CarryItem> brokenItems = new ();
    private List<CarryItem> allItems = new ();
    [SerializeField] private int maxUpperLevelItemsInHeist = 2;
    [SerializeField] private int minUpperLevelItemsInHeist = 1;
    [SerializeField] private int totalItemsInHeist = 5;
    private float previousTime = 420f;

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
        allItems = Object.FindObjectsByType<CarryItem>(FindObjectsSortMode.None).ToList();

        Shuffle(allItems);

        int upperLevelCount = 0;

        foreach (var item in allItems)
        {
            if (item.upperLevel && upperLevelCount < minUpperLevelItemsInHeist)
            {
                itemsToDeliver.Add(item);
                upperLevelCount++;
            }
        }

        foreach (var item in allItems)
        {
            if (itemsToDeliver.Contains(item))
                continue; // already picked

            if (item.upperLevel)
            {
                if (upperLevelCount >= maxUpperLevelItemsInHeist)
                    continue; // skip upper-level if we reached the max
                upperLevelCount++;
            }

            itemsToDeliver.Add(item);

            if (itemsToDeliver.Count >= totalItemsInHeist)
                break; // stop when we reached the total
        }

        if (upperLevelCount < minUpperLevelItemsInHeist)
        {
            Debug.Log("minimumUpperlevel items not met");
        }

        Debug.Log($"{itemsToDeliver.Count} heist Items");

        PushTimerToUI();
        PushItemListToUI();
    }

    // Update is called once per frame
    void Update()
    {
        if(!isGameOver && isGameStarted)
        {
            TimerUpdate(Time.deltaTime);
        }
        if(allItems.Count == brokenItems.Count && !isGameOver)
        {   
            allItemsBroken = true;
            isGameOver = true;
            EndGameManager.Instance.EndGame();
        }
        if(allItems.Count == deliveredItems.Count + brokenItems.Count && !isGameOver)
        {         
            isGameOver = true;
            EndGameManager.Instance.EndGame();
        }
        if(allItems.Count == deliveredItems.Count && !isGameOver)
        {
            isGameOver = true;
            allItemsDelivered = true;
            EndGameManager.Instance.EndGame();
        }
    }

    // Handle timer updates
    public void StartGame()
    {
        isGameStarted = true;
        PushTimerToUI();
    }

    public void StopGame()
    {
        isGameOver = true;
        EndGameManager.Instance.EndGame();
        PushTimerToUI();
    }

    private void TimerUpdate(float deltaTime)
    {   
        timeLimit -= deltaTime;
        if (timeLimit < 0f) timeLimit = 0f;

        PushTimerToUI();
        if(timeLimit <= 0f)
        {
            isGameOver = true;

            EndGameManager.Instance.EndGame();
        }
    }

    private void PushTimerToUI()
    {
        if(uiManager != null)
        {
            if (previousTime > 30f && timeLimit <= 30.0f)
            {
                AudioManager.Instance.PlayAt(AudioEvents.Instance.environment_alarm, Vector3.zero, 0.0f);
            }
            previousTime = timeLimit;
            bool alarmSoon = timeLimit <= 30f && timeLimit > 0f;
            uiManager.SetTimer(timeLimit, alarmSoon);
        }
    }

    public void PushItemListToUI()
    {
        uiManager.SetItemList(itemsToDeliver, deliveredItems);
    }

    public void UnregisterItem(CarryItem item)
    {   
        if(item == null) return;
        if(deliveredItems.Contains(item)) return;

        if (item.isBroken && !brokenItems.Contains(item))
        {   
            Debug.Log($"Registered broken item: {item.name}");
            brokenItems.Add(item);
            PushItemListToUI();
            return;
        }

        deliveredItems.Add(item);
        AudioManager.Instance.PlayAt(AudioEvents.Instance.environment_deliverItem, item.transform.position, 0.0f);

        float earnedPoints;
        item.isDelivered = true;
        if (itemsToDeliver.Contains(item)){

            earnedPoints = item.points * 5;
        }
        else
        {
            earnedPoints = item.points;
        }

        PushItemListToUI();

        totalPoints += earnedPoints;
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }





}
