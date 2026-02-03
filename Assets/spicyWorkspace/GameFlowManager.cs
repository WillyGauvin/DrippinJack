using System.Collections.Generic;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{   
    public UIManager uiManager;

    public static GameFlowManager Instance;
    public bool isGameOver = false;
    public bool isGameWon = false;
    public bool isGameStarted = false;
    public int totalPoints = 0;

    public List<CarryItem> itemsToDeliver = new ();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    

        foreach (var item in Object.FindObjectsByType<CarryItem>(FindObjectsSortMode.None))
        {
            if (item.heistItem)
                itemsToDeliver.Add(item);
        }

        if (Instance == null)
            Instance = this;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnregisterItem(CarryItem item)
    {   
        itemsToDeliver.Remove(item);
        if(item.isBroken == false ) return;
        totalPoints += item.points;
        uiManager.UpdateScoreText(item.points);
        
    }

    



}
